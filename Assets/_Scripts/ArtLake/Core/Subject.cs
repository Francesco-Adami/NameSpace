using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace ArtLake.Core
{
    public interface IObserver
    {
        public void OnNotify<T>(T action) where T : System.Enum;
    }

    public class Subject : MonoBehaviour
    {
        protected List<IObserver> _observers = new List<IObserver>();

        public void RegisterObserver(IObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void UnregisterObserver(IObserver observer)
        {
            if (_observers.Contains(observer))
            {
                _observers.Remove(observer);
            }
        }

        public void Notify<T>(T action) where T : System.Enum
        {
            _observers.ForEach(observer => observer.OnNotify(action));
        }
    }
}

