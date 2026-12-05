using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace prak7_TRPO_Vysotskiy.Models
{
    public class ElectricityUsage : INotifyPropertyChanged
    {
        private string _address = "";
        private double _consumption;
        private double _rate;
        private double? _benefit;

        public string Address
        {
            get { return _address; }
            set
            {
                _address = value;
                OnPropertyChanged();
            }
        }

        public double Consumption
        {
            get { return _consumption; }
            set
            {
                _consumption = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Payment));
            }
        }

        public double Rate
        {
            get { return _rate; }
            set
            {
                _rate = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Payment));
            }
        }

        public double? Benefit
        {
            get { return _benefit; }
            set
            {
                _benefit = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Payment));
            }
        }

        public double Payment
        {
            get
            {
                return Consumption * Rate * (1 - (Benefit ?? 0));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
