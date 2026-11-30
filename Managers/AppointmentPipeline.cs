using ClinicApp.Models;
using ConsoleApp1.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClinicApp.Managers;

public class AppointmentPipeline
{
    private AppointmentFilter _filter;
    private AppointmentProcessor _processor;

    public AppointmentPipeline()
    {
        _filter = new AppointmentFilter();
        _processor = new AppointmentProcessor();
    }

    public AppointmentPipeline Filter(Func<Appointment, bool> predicate)
    {
        _filter.Add(predicate);
        return this;
    }

    public AppointmentPipeline Then(Action<Appointment> action)
    {
        _processor.Run(action);
        return this;
    }

    public int Execute(IEnumerable<Appointment> source)
    {
        Appointment[] selected = _filter.Apply(source).ToArray();
        _processor.Execute(selected);
        return selected.Length;
    }

    public void Reset()
    {
        _filter.Reset();
        _processor.Clear();
    }
}