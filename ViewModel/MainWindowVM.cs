using Interfaces;
using SharedModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;

namespace ViewModels;

public class MainWindowVM: INotifyPropertyChanged
{
    private readonly IGetBloodSugarService _bloodSugarService;
    private string _bloodSugar;

    public MainWindowVM(IGetBloodSugarService GetBloodSugarService)
    {
        _bloodSugarService = GetBloodSugarService;
        BgColor = "#282828";
        StartLoopAsync();
    }

    public string? BloodSugar
    {
        get => _bloodSugar;
        set
        {
            if (_bloodSugar != value)
            {
                _bloodSugar = value;
                OnPropertyChanged();
            }
        }
    }
    public string? BloodSugarColor
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropertyChanged();
            }
        }
    }
    public string? BgColor
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropertyChanged();
            }
        }
    }
    public string? Trend
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropertyChanged();
            }
        }
    }
    public string? TimeStamp
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropertyChanged();
            }
        }
    }

    public async Task StartLoopAsync()
    {
        while (true)
        {
            await LoadAsync();
            await Task.Delay(TimeSpan.FromSeconds(300));
        }
    }
    public async Task LoadAsync()
    {
        BloodSugar = "Getting value..";
        var json = await _bloodSugarService.GetLatestGlucoseJsonAsync();

        if (!string.IsNullOrWhiteSpace(json))
        {
            using var doc = JsonDocument.Parse(json);

            var first = doc.RootElement[0];

            double value = first.GetProperty("Value").GetDouble();
            string? trend = first.GetProperty("Trend").GetString();
            string? wt = first.GetProperty("WT").GetString();
            string? st = first.GetProperty("ST").GetString();
            string? dt = first.GetProperty("DT").GetString();
            double BloodSugarmmol = value / 18;

            BloodSugar = BloodSugarmmol.ToString("F1");
            Trend = GetTrendText(trend);
            TimeStamp = ParseDexcomDate(dt)?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")
                  ?? "Unknown time";
            BloodSugarColor = GetBloodSugarColor(BloodSugarmmol);
            TimeCheck(TimeStamp);

        }
        else
        {
            BloodSugar = "got no value!!!";
        }
    }

    private void TimeCheck(string timeStamp)
    {
        if (DateTime.TryParse(timeStamp, out DateTime parsedTime))
        {
            if (DateTime.Now - parsedTime > TimeSpan.FromMinutes(30))
            {
                BgColor = "Red";
            }
            else
            {
                BgColor = "#282828";
            }
        }
    }

    private string GetBloodSugarColor(double bloodSugar)
    {
        if (bloodSugar < 3.0 || bloodSugar > 15.0)
            return "red";

        if (bloodSugar < 4.0 || bloodSugar > 10.0)
            return "Yellow";

        return "Green";
    }
    private DateTimeOffset? ParseDexcomDate(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        var match = Regex.Match(input, @"Date\((\d+)([+-]\d{4})?\)");
        if (!match.Success)
            return null;

        if (!long.TryParse(
                match.Groups[1].Value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var milliseconds))
        {
            return null;
        }

        return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);
    }

    private string GetTrendText(string? trend) => trend switch
    {
        "DoubleUp" => "↟",
        "SingleUp" => "↑",
        "FortyFiveUp" => "↗",
        "Flat" => "→",
        "FortyFiveDown" => "↘",
        "SingleDown" => "↓",
        "DoubleDown" => "↡",
        "None" => "-",
        "NotComputable" => "?",
        "NonComputable" => "?",
        _ => "?"
    };

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
