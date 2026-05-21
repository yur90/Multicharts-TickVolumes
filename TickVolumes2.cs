#region Using declarations
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Xml.Serialization;
using NinjaTrader.Cbi;
using NinjaTrader.Data;
using NinjaTrader.Gui.Chart;
#endregion

// This namespace holds all indicators and is required. Do not change it.
namespace NinjaTrader.Indicator
{
    /// <summary>
    /// 
    /// </summary>
    [Description("")]
    public class TickVolumes22 : Indicator
    {
        #region Variables
        // Wizard generated variables
            private int filter = 1; // Default setting for Filter
			private string soundFileName="Alert1.wav";

        // User defined variables (add any user defined variables below)
		
			int FigureNameINT=1;
			
			double PrevClose;
			bool FirstBar=false;
        #endregion

        /// <summary>
        /// This method is used to configure the indicator and is called once before any bar data is loaded.
        /// </summary>
        protected override void Initialize()
        {
            CalculateOnBarClose	= false;
            Overlay				= true;
            PriceTypeSupported	= false;
        }

        /// <summary>
        /// Called on each bar update event (incoming tick)
        /// </summary>
        protected override void OnBarUpdate()
        {
            // Use this method for calculating your indicator values. Assign a value to each
            // plot below by replacing 'Close[0]' with your own formula.
        	
			if (!FirstBar)
			{
				PrevClose=Close[0];
				FirstBar=true;
			}
			
			if (FirstBar)
			{
				if (Volume[0]>=filter)
				{
					
					
					if (!Historical && soundFileName!="") PlaySound(soundFileName);


				}
			}
			PrevClose=Close[0];
		}

        #region Properties

        [Description("")]
        [Category("Parameters")]
        public int Filter
        {
            get { return filter; }
            set { filter = Math.Max(1, value); }
        }
		
		[Description("Name of file with Sound")]
        [Category("Parameters")]
        public string SoundFileName
        {
            get { return soundFileName; }
            set { soundFileName = value; }
        }

        #endregion
    }
}

#region NinjaScript generated code. Neither change nor remove.
// This namespace holds all indicators and is required. Do not change it.
namespace NinjaTrader.Indicator
{
    public partial class Indicator : IndicatorBase
    {
        private TickVolumes22[] cacheTickVolumes22 = null;

        private static TickVolumes22 checkTickVolumes22 = new TickVolumes22();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public TickVolumes22 TickVolumes22(int filter, string soundFileName)
        {
            return TickVolumes22(Input, filter, soundFileName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public TickVolumes22 TickVolumes22(Data.IDataSeries input, int filter, string soundFileName)
        {
            checkTickVolumes22.Filter = filter;
            filter = checkTickVolumes22.Filter;
            checkTickVolumes22.SoundFileName = soundFileName;
            soundFileName = checkTickVolumes22.SoundFileName;

            if (cacheTickVolumes22 != null)
                for (int idx = 0; idx < cacheTickVolumes22.Length; idx++)
                    if (cacheTickVolumes22[idx].Filter == filter && cacheTickVolumes22[idx].SoundFileName == soundFileName && cacheTickVolumes22[idx].EqualsInput(input))
                        return cacheTickVolumes22[idx];

            TickVolumes22 indicator = new TickVolumes22();
            indicator.BarsRequired = BarsRequired;
            indicator.CalculateOnBarClose = CalculateOnBarClose;
            indicator.Input = input;
            indicator.Filter = filter;
            indicator.SoundFileName = soundFileName;
            indicator.SetUp();

            TickVolumes22[] tmp = new TickVolumes22[cacheTickVolumes22 == null ? 1 : cacheTickVolumes22.Length + 1];
            if (cacheTickVolumes2 != null)
                cacheTickVolumes2.CopyTo(tmp, 0);
            tmp[tmp.Length - 1] = indicator;
            cacheTickVolumes2 = tmp;
            Indicators.Add(indicator);

            return indicator;
        }

    }
}

// This namespace holds all market analyzer column definitions and is required. Do not change it.
namespace NinjaTrader.MarketAnalyzer
{
    public partial class Column : ColumnBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Gui.Design.WizardCondition("Indicator")]
        public Indicator.TickVolumes2 TickVolumes2(int filter, string soundFileName)
        {
            return _indicator.TickVolumes2(Input, filter, soundFileName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Indicator.TickVolumes2 TickVolumes2(Data.IDataSeries input, int filter, string soundFileName)
        {
            return _indicator.TickVolumes2(input, filter, soundFileName);
        }

    }
}

// This namespace holds all strategies and is required. Do not change it.
namespace NinjaTrader.Strategy
{
    public partial class Strategy : StrategyBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Gui.Design.WizardCondition("Indicator")]
        public Indicator.TickVolumes2 TickVolumes2(int filter, string soundFileName)
        {
            return _indicator.TickVolumes2(Input, filter, soundFileName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Indicator.TickVolumes2 TickVolumes2(Data.IDataSeries input, int filter, string soundFileName)
        {
            if (InInitialize && input == null)
                throw new ArgumentException("You only can access an indicator with the default input/bar series from within the 'Initialize()' method");

            return _indicator.TickVolumes2(input, filter, soundFileName);
        }

    }
}
#endregion
