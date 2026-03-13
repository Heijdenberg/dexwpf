using System;
using System.Collections.Generic;
using System.Text;

namespace SharedModels;

public class BloodSugar
{
    public BloodSugar(DateTimeOffset date, double bloodSugarValue, string trend)
    {
        this.date = date;
        BloodSugarValue = bloodSugarValue;
        Trend = trend;
    }
    public DateTimeOffset date { get; set; }
    public double BloodSugarValue { get; set; }
    public string Trend { get; set; }
}
