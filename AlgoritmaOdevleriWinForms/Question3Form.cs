namespace AlgoritmaOdevleriWinForms;

public sealed class Question3Form : Form
{
    private readonly TextBox _trainTextBox = new();
    private readonly TextBox _timeTextBox = new();
    private readonly ComboBox _typeComboBox = new();
    private readonly ListBox _scheduleListBox = new();
    private readonly TextBox _logTextBox = new();
    private readonly PriorityQueue<TrainEvent, int> _queue = new();
    private readonly Dictionary<int, TrainEvent> _activeEvents = new();
    private int _nextId = 1;

    public Question3Form()
    {
        Text = "Soru 3 - Hızlı Tren Otomasyonu";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(900, 600);

        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(10)
        };

        _trainTextBox.Width = 110;
        _timeTextBox.Width = 70;
        _timeTextBox.Text = "08:00";
        _typeComboBox.Width = 100;
        _typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _typeComboBox.Items.AddRange(new object[] { "Kalkış", "Varış" });
        _typeComboBox.SelectedIndex = 0;

        topPanel.Controls.Add(new Label { Text = "Tren:", AutoSize = true, Padding = new Padding(0, 10, 0, 0) });
        topPanel.Controls.Add(_trainTextBox);
        topPanel.Controls.Add(new Label { Text = "Saat (HH:mm):", AutoSize = true, Padding = new Padding(0, 10, 0, 0) });
        topPanel.Controls.Add(_timeTextBox);
        topPanel.Controls.Add(new Label { Text = "Olay:", AutoSize = true, Padding = new Padding(0, 10, 0, 0) });
        topPanel.Controls.Add(_typeComboBox);
        topPanel.Controls.Add(CreateButton("Sefer Ekle", AddEvent));
        topPanel.Controls.Add(CreateButton("Sıradaki Olay", PeekNextEvent));
        topPanel.Controls.Add(CreateButton("Olayı İşle", ProcessNextEvent));
        topPanel.Controls.Add(CreateButton("Temizle", ClearAll));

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
        split.Panel1.Controls.Add(new Label { Text = "Zamanlanmış Olaylar", Dock = DockStyle.Top, Height = 28, TextAlign = ContentAlignment.MiddleCenter });
        split.Panel2.Controls.Add(_logTextBox);
        split.Panel2.Controls.Add(new Label { Text = "İşlem Günlüğü", Dock = DockStyle.Top, Height = 28, TextAlign = ContentAlignment.MiddleCenter });

        Controls.Add(split);
        Controls.Add(topPanel);

    }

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

    private void AddEvent()
    {
        var trainName = string.IsNullOrWhiteSpace(_trainTextBox.Text) ? $"HT-{_nextId:000}" : _trainTextBox.Text.Trim();
        if (!TimeOnly.TryParse(_timeTextBox.Text, out var time))
        {
            MessageBox.Show("Saat bilgisini HH:mm formatında giriniz.");
            return;
        }

        var trainEvent = new TrainEvent(_nextId++, trainName, _typeComboBox.Text, time);
        var priority = time.Hour * 60 + time.Minute;

        _queue.Enqueue(trainEvent, priority);
        _activeEvents[trainEvent.Id] = trainEvent;
        AppendLog($"Eklendi: {trainEvent}");
        RefreshSchedule();
    }

    private void PeekNextEvent()
    {
        if (TryPeekActiveEvent(out var trainEvent))
        {
            AppendLog($"Sıradaki olay: {trainEvent}");
        }
        else
        {
            AppendLog("Sırada bekleyen olay yok.");
        }
    }

    private void ProcessNextEvent()
    {
        if (TryDequeueActiveEvent(out var trainEvent))
        {
            AppendLog($"İşlendi: {trainEvent}");
            RefreshSchedule();
        }
        else
        {
            AppendLog("İşlenecek olay kalmadı.");
        }
    }

    private void ClearAll()
    {
        _queue.Clear();
        _activeEvents.Clear();
        _scheduleListBox.Items.Clear();
        _logTextBox.Clear();
        _nextId = 1;
    }

    private void RefreshSchedule()
    {
        _scheduleListBox.Items.Clear();
        foreach (var item in _activeEvents.Values.OrderBy(x => x.Time))
        {
            _scheduleListBox.Items.Add(item.ToString());
        }
    }

    private void AppendLog(string text)
    {
        _logTextBox.AppendText($"{DateTime.Now:HH:mm:ss} - {text}{Environment.NewLine}");
    }

    private bool TryPeekActiveEvent(out TrainEvent trainEvent)
    {
        while (_queue.TryPeek(out var nextEvent, out _))
        {
            if (_activeEvents.ContainsKey(nextEvent.Id))
            {
                trainEvent = nextEvent;
                return true;
            }

            _queue.Dequeue();
        }

        trainEvent = null!;
        return false;
    }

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

    private sealed record TrainEvent(int Id, string TrainName, string EventType, TimeOnly Time)
    {
        public override string ToString()
        {
            return $"{Time:HH:mm} - {TrainName} - {EventType}";
        }
    }
}
