using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace prak7_TRPO_Vysotskiy.Models
{
    public class Product : INotifyPropertyChanged
    {
        private int _id;
        private string _name = "";
        private double _price;
        private double? _discount;

        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged();
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public double Price
        {
            get { return _price; }
            set
            {
                _price = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PriceDiscount));
            }
        }

        public double? Discount
        {
            get { return _discount; }
            set
            {
                _discount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PriceDiscount));
            }
        }

        public double PriceDiscount
        {
            get
            {
                double discountAmount = Price * (Discount ?? 0);

                return discountAmount == 0 ? 0 : Price - discountAmount;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
