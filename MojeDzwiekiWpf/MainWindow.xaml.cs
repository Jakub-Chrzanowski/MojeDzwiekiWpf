using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace MojeDzwiekiWpf
{
    public partial class MainWindow : Window
    {
        private List<Album> albums = new List<Album>();
        private int currentIndex = 0;
        private readonly string dataFile = "C:\\Users\\Student\\source\\repos\\MojeDzwiekiWpf\\MojeDzwiekiWpf\\Data.txt";

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            if (albums.Count > 0)
                ShowAlbum(0);
            else
                MessageBox.Show("Brak albumów do wyświetlenia (lista jest pusta).", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void LoadData()
        {
            try
            {
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string dataPath = Path.Combine(exeDir, dataFile);

                if (!File.Exists(dataPath))
                {
                    // Spróbuj też ścieżki roboczej (przy debugowaniu)
                    dataPath = Path.Combine(Directory.GetCurrentDirectory(), dataFile);
                    if (!File.Exists(dataPath))
                    {
                        MessageBox.Show($"Plik {dataFile} nie został znaleziony w katalogu aplikacji.\nUpewnij się, że Data.txt jest ustawiony jako 'Copy to Output Directory = Always'.", "Brak pliku", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                var rawLines = File.ReadAllLines(dataPath);

                // Usuń BOM z pierwszej linii, jeśli jest
                if (rawLines.Length > 0 && rawLines[0].Length > 0 && rawLines[0][0] == '\uFEFF')
                    rawLines[0] = rawLines[0].TrimStart('\uFEFF');

                List<string> buffer = new List<string>();

                foreach (var raw in rawLines)
                {
                    var line = raw?.Trim();
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        if (buffer.Count == 5)
                        {
                            TryParseAndAdd(buffer);
                        }
                        buffer.Clear();
                    }
                    else
                    {
                        buffer.Add(line);
                    }
                }

                // ostatni album, gdy plik nie kończy się pustą linią
                if (buffer.Count == 5)
                    TryParseAndAdd(buffer);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd przy wczytywaniu Data.txt: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TryParseAndAdd(List<string> data)
        {
            try
            {
                // Bezpieczne odczyty
                var artist = data[0].Trim();
                var title = data[1].Trim();
                title = TrimQuotes(title);
                int.TryParse(data[2], out int tracks);
                int.TryParse(data[3], out int year);
                long.TryParse(data[4], out long downloads);

                albums.Add(new Album
                {
                    Artist = artist,
                    Title = title,
                    Tracks = tracks,
                    Year = year,
                    Downloads = downloads,
                });
            }
            catch
            {
                // pomiń błędny wpis
            }
        }

        private string TrimQuotes(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            s = s.Trim();
            // usuń różne rodzaje cudzysłowów na początku i końcu
            while (s.Length >= 2 && (IsQuote(s[0]) || IsQuote(s[s.Length - 1])))
            {
                if (IsQuote(s[0])) s = s.Substring(1);
                if (s.Length == 0) break;
                if (s.Length >= 1 && IsQuote(s[s.Length - 1])) s = s.Substring(0, s.Length - 1);
                s = s.Trim();
            }
            return s;
        }

        private bool IsQuote(char c)
        {
            return c == '"' || c == '“' || c == '”' || c == '„' || c == '‟' || c == 'ʼ' || c == '\'';
        }

        private void ShowAlbum(int index)
        {
            if (albums.Count == 0) return;
            currentIndex = (index % albums.Count + albums.Count) % albums.Count; // bezpieczne zawijanie
            var a = albums[currentIndex];

            TbArtist.Text = a.Artist;
            TbTitle.Text = $"\"{a.Title}\"";
            TbTracks.Text = $"{a.Tracks} utworów";
            TbYear.Text = a.Year > 0 ? a.Year.ToString() : "";
            TbDownloads.Text = a.Downloads.ToString();

            ImgCover.Source = null;
        }
        private void SaveData()
        {
            try
            {
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string dataPath = Path.Combine(exeDir, dataFile);

                using (StreamWriter sw = new StreamWriter(dataPath, false))
                {
                    foreach (var a in albums)
                    {
                        sw.WriteLine(a.Artist);
                        sw.WriteLine($"\"{a.Title}\"");
                        sw.WriteLine(a.Tracks);
                        sw.WriteLine(a.Year);
                        sw.WriteLine(a.Downloads);
                        sw.WriteLine(); // pusta linia jako separator
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd zapisu do pliku: " + ex.Message);
            }
        }

        private void BtnLeft_Click(object sender, RoutedEventArgs e)
        {
            if (albums.Count == 0) return;
            ShowAlbum(currentIndex - 1);
        }

        private void BtnRight_Click(object sender, RoutedEventArgs e)
        {
            if (albums.Count == 0) return;
            ShowAlbum(currentIndex + 1);
        }

        private void BtnDownload_Click(object sender, RoutedEventArgs e)
        {
            if (albums.Count == 0) return;

            albums[currentIndex].Downloads += 1;
            TbDownloads.Text = albums[currentIndex].Downloads.ToString();

            SaveData();
        }
    }
}
