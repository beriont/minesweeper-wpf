using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeperGame.ViewModel
{
    public class MineSweeperField : ViewModelBase
    {
        private String _content = "";
        private Boolean _isCovered = true;

        public String Content
        {
            get { return _content; }
            set
            {
                if (_content != value)
                {
                    _content = value;
                    OnPropertyChanged();
                }
            }
        }

        public Boolean IsCovered
        {
            get { return _isCovered; }
            set
            {
                if (_isCovered != value)
                {
                    _isCovered = value;
                    OnPropertyChanged();
                }
            }
        }

        public Int32 X { get; set; }

        public Int32 Y { get; set; }

        public DelegateCommand? FieldChangeCommand { get; set; }
    }
}
