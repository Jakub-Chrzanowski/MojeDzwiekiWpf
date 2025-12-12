// Album.cs
using System.ComponentModel;

namespace MojeDzwiekiWpf
{
    public class Album : INotifyPropertyChanged
    {
        public string Artist { get; set; }
        public string Title { get; set; }
        public int Tracks { get; set; }
        public int Year { get; set; }

        private long downloads;
        public long Downloads
        {
            get => downloads;
            set { downloads = value; OnPropertyChanged(nameof(Downloads)); }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
