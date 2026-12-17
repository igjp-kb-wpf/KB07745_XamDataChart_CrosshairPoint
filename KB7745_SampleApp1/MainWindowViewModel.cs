using KB7745_SampleApp1.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB7745_SampleApp1
{
    internal class MainWindowViewModel
    {
        private ObservableCollection<SampleCategoryDataItem> _sampleData;

        public ObservableCollection<SampleCategoryDataItem> SampleData
        {
            get { return _sampleData; }
            set { _sampleData = value; }
        }

        public MainWindowViewModel()
        {
            _sampleData = new ObservableCollection<SampleCategoryDataItem>();
            _sampleData.Add(new SampleCategoryDataItem { Category = "A", Value = 85 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "B", Value = 50 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "C", Value = 75 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "D", Value = 100 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "E", Value = 80 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "F", Value = 40 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "G", Value = 80 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "H", Value = 75 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "I", Value = 80 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "J", Value = 85 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "K", Value = 50 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "L", Value = 85 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "M", Value = 50 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "N", Value = 75 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "O", Value = 100 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "P", Value = 80 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "Q", Value = 40 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "R", Value = 80 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "S", Value = 75 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "T", Value = 80 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "U", Value = 85 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "W", Value = 50 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "V", Value = 85 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "X", Value = 50 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "Y", Value = 75 });
            _sampleData.Add(new SampleCategoryDataItem { Category = "Z", Value = 100 });
        }
    }
}
