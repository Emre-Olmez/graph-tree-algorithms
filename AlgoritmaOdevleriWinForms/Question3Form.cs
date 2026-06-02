namespace AlgoritmaOdevleriWinForms;

// Oncelik kuyrugu kullanarak tren olaylarini zaman sirasinda yoneten form.
public sealed class Question3Form : Form
{
    // Tren adi girisi.
    private readonly TextBox _trainTextBox = new();

    // Saat girisi.
    private readonly TextBox _timeTextBox = new();

    // Olay tipinin kalkis mi varis mi oldugunu secer.
    private readonly ComboBox _typeComboBox = new();

    // Kuyrukta aktif bekleyen olaylari listeler.
    private readonly ListBox _scheduleListBox = new();

    // Yapilan islemlerin zaman damgali gunlugu.
    private readonly TextBox _logTextBox = new();

    // Olaylari dakika bazli oncelige gore saklayan yapi.
    private readonly PriorityQueue<TrainEvent, int> _queue = new();

    // Kuyruktan silme dogrudan desteklenmedigi icin aktif olaylar ayrica tutulur.
    private readonly Dictionary<int, TrainEvent> _activeEvents = new();

    // Her yeni olaya benzersiz kimlik vermek icin sayac.
    private int _nextId = 1;

    public Question3Form()
    {
        Text = "Soru 3 - HÄ±zlÄ± Tren Otomasyonu";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(900, 600);

        // Girdi alanlari ve komut butonlari ust bolumde tutulur.
        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(10)
        };

        _trainTextBox.Width = 110;

        // Varsayilan saat ornegi kullaniciyi yonlendirmek icindir.
        _timeTextBox.Width = 70;
        _timeTextBox.Text = "08:00";

        // Olay tipi sadece listeden secilsin diye DropDownList kullanilir.
        _typeComboBox.Width = 100;
        _typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _typeComboBox.Items.AddRange(new object[] { "KalkÄ±ÅŸ", "VarÄ±ÅŸ" });
        _typeComboBox.SelectedIndex = 0;

        topPanel.Controls.Add(new Label { Text = "Tren:", AutoSize = true, Padding = new Padding(0, 10, 0, 0) });
        topPanel.Controls.Add(_trainTextBox);
        topPanel.Controls.Add(new Label { Text = "Saat (HH:mm):", AutoSize = true, Padding = new Padding(0, 10, 0, 0) });
        topPanel.Controls.Add(_timeTextBox);
        topPanel.Controls.Add(new Label { Text = "Olay:", AutoSize = true, Padding = new Padding(0, 10, 0, 0) });
        topPanel.Controls.Add(_typeComboBox);
        topPanel.Controls.Add(CreateButton("Sefer Ekle", AddEvent));
        topPanel.Controls.Add(CreateButton("SÄ±radaki Olay", PeekNextEvent));
        topPanel.Controls.Add(CreateButton("OlayÄ± Ä°ÅŸle", ProcessNextEvent));
        topPanel.Controls.Add(CreateButton("Temizle", ClearAll));

        // Sol taraf bekleyen olaylari, sag taraf loglari gosterir.
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 360
        };

        _scheduleListBox.Dock = DockStyle.Fill;
        _logTextBox.Dock = DockStyle.Fill;
        _logTextBox.Multiline = true;
        _logTextBox.ReadOnly = true;
        _logTextBox.ScrollBars = ScrollBars.Vertical;

        split.Panel1.Controls.Add(_scheduleListBox);
        split.Panel1.Controls.Add(new Label { Text = "ZamanlanmÄ±ÅŸ Olaylar", Dock = DockStyle.Top, Height = 28, TextAlign = ContentAlignment.MiddleCenter });
        split.Panel2.Controls.Add(_logTextBox);
        split.Panel2.Controls.Add(new Label { Text = "Ä°ÅŸlem GÃ¼nlÃ¼ÄŸÃ¼", Dock = DockStyle.Top, Height = 28, TextAlign = ContentAlignment.MiddleCenter });

        Controls.Add(split);
        Controls.Add(topPanel);
    }

    // Arayuzde tekrar eden buton olusturma kalibi.
    private Button CreateButton(string text, Action action)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Margin = new Padding(6)
        };

        button.Click += (_, _) => action();
        return button;
    }

    // Yeni tren olayini kuyruga ekler.
    private void AddEvent()
    {
        // Tren adi girilmezse otomatik numaralandirma yapilir.
        var trainName = string.IsNullOrWhiteSpace(_trainTextBox.Text) ? $"HT-{_nextId:000}" : _trainTextBox.Text.Trim();

        if (!TimeOnly.TryParse(_timeTextBox.Text, out var time))
        {
            MessageBox.Show("Saat bilgisini HH:mm formatÄ±nda giriniz.");
            return;
        }

        // Olay nesnesi ve dakikaya cevrilmis oncelik degeri uretilir.
        var trainEvent = new TrainEvent(_nextId++, trainName, _typeComboBox.Text, time);
        var priority = time.Hour * 60 + time.Minute;

        _queue.Enqueue(trainEvent, priority);
        _activeEvents[trainEvent.Id] = trainEvent;
        AppendLog($"Eklendi: {trainEvent}");
        RefreshSchedule();
    }

    // Kuyruktaki en yakin olayi silmeden gosterir.
    private void PeekNextEvent()
    {
        if (TryPeekActiveEvent(out var trainEvent))
        {
            AppendLog($"SÄ±radaki olay: {trainEvent}");
        }
        else
        {
            AppendLog("SÄ±rada bekleyen olay yok.");
        }
    }

    // Kuyruktaki en yakin aktif olayi cikarir ve islenmis sayar.
    private void ProcessNextEvent()
    {
        if (TryDequeueActiveEvent(out var trainEvent))
        {
            AppendLog($"Ä°ÅŸlendi: {trainEvent}");
            RefreshSchedule();
        }
        else
        {
            AppendLog("Ä°ÅŸlenecek olay kalmadÄ±.");
        }
    }

    // Tum kuyruk ve arayuz verilerini sifirlar.
    private void ClearAll()
    {
        _queue.Clear();
        _activeEvents.Clear();
        _scheduleListBox.Items.Clear();
        _logTextBox.Clear();
        _nextId = 1;
    }

    // Bekleyen aktif olaylari zaman sirasinda listeler.
    private void RefreshSchedule()
    {
        _scheduleListBox.Items.Clear();

        foreach (var item in _activeEvents.Values.OrderBy(x => x.Time))
        {
            _scheduleListBox.Items.Add(item.ToString());
        }
    }

    // Log kutusuna zaman damgali satir ekler.
    private void AppendLog(string text)
    {
        _logTextBox.AppendText($"{DateTime.Now:HH:mm:ss} - {text}{Environment.NewLine}");
    }

    // PriorityQueue icinden gecerli ve henuz aktif olan ilk kaydi bulur.
    private bool TryPeekActiveEvent(out TrainEvent trainEvent)
    {
        while (_queue.TryPeek(out var nextEvent, out _))
        {
            if (_activeEvents.ContainsKey(nextEvent.Id))
            {
                trainEvent = nextEvent;
                return true;
            }

            // Artık aktif olmayan eski kayitlar kuyruktan sessizce atilir.
            _queue.Dequeue();
        }

        trainEvent = null!;
        return false;
    }

    // PriorityQueue icinden gecerli aktif olayi cekip aktif listeden de siler.
    private bool TryDequeueActiveEvent(out TrainEvent trainEvent)
    {
        while (_queue.TryDequeue(out var nextEvent, out _))
        {
            if (_activeEvents.Remove(nextEvent.Id))
            {
                trainEvent = nextEvent;
                return true;
            }
        }

        trainEvent = null!;
        return false;
    }

    // Tren olayini tek nesnede toplar.
    private sealed record TrainEvent(int Id, string TrainName, string EventType, TimeOnly Time)
    {
        public override string ToString()
        {
            return $"{Time:HH:mm} - {TrainName} - {EventType}";
        }
    }
}
