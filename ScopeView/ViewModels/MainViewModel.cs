using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using SciChart.Charting.Model.ChartSeries;
using SciChart.Charting.Model.DataSeries;
using SciChart.Charting.Visuals.RenderableSeries;
using SciChart.Data.Model;


namespace ScopeView.ViewModels
{
    public class MainViewModel : BindableObject
    {
        private string _chartTitle = "Señales simultáneas";
        private string _xAxisTitle = "Voltaje";
        private string _yAxisTitle = "Corriente";


        private ObservableCollection<IRenderableSeriesViewModel> _renderableSeries;

        public MainViewModel()
        {
            var dummyDataProvider = new DummyDataProvider();
            var lineData = new XyDataSeries<double, double>() { SeriesName = "TestingSeries" };
            _renderableSeries = new ObservableCollection<IRenderableSeriesViewModel>();
            RenderableSeries.Add(new LineRenderableSeriesViewModel()
            {
                StrokeThickness = 2,
                Stroke = Colors.SteelBlue,
                DataSeries = lineData,
                StyleKey = "LineSeriesStyle"
            });

            var initialDataValues = dummyDataProvider.GetHistoricalData();
            lineData.Append(initialDataValues.XValues, initialDataValues.YValues);
            dummyDataProvider.SubscribeUpdates((newValues) =>
            {
                lineData.Append(newValues.XValues, newValues.YValues);
                lineData.InvalidateParentSurface(RangeMode.ZoomToFit);
            });
        }
        
        private bool _enableZoom = true;
        public bool EnableZoom
        {
            get { return _enableZoom; }
            set { 
                if(_enableZoom != value) {  
                    _enableZoom = value;
                    OnPropertyChanged("EnableZoom");
                    if(_enableZoom) EnablePan = false;
                }
            }
        }

        private bool  _enablePan;
        public bool EnablePan
        {
            get { return _enablePan; }
            set
            {
                if (_enablePan != value)
                {
                    _enablePan = value;
                    OnPropertyChanged("EnablePan");
                    if (_enablePan) EnableZoom = false;
                }
            }
        }


        public ObservableCollection<IRenderableSeriesViewModel> RenderableSeries
        {
            get { return _renderableSeries; }
            set
            {
                _renderableSeries = value;
                OnPropertyChanged("RenderableSeries");
            }
        }

        public string ChartTitle
        {
            get { return _chartTitle; }
            set
            {
                _chartTitle = value;
                OnPropertyChanged("ChartTitle");

            }
        }
        public string XAxisTitle
        {
            get { return _xAxisTitle; }
            set
            {
                _xAxisTitle = value;
                OnPropertyChanged("XAxisTitle");
            }
        }
        public string YAxisTitle
        {
            get { return _yAxisTitle; }
            set
            {
                _yAxisTitle = value;
                OnPropertyChanged("YAxisTitle");
            }
        }

    }

}
