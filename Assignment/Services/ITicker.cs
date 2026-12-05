using System;

namespace Assignment.Services
{
    /// <summary>
    /// Izvor periodičnih „otkucaja“. Odvaja tajming od logike napretka:
    /// u aplikaciji je to pravi tajmer, a u unit testovima lažni ticker koji se okida ručno.
    /// </summary>
    public interface ITicker : IDisposable
    {
        event EventHandler Tick;

        void Start();

        void Stop();
    }
}
