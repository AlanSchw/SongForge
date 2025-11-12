using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;
using System.Windows;

namespace SongForge
{
    public class RowDefinitionHeightAnimation : AnimationTimeline
    {
        public static readonly DependencyProperty FromProperty = DependencyProperty.Register("From", typeof(double), typeof(RowDefinitionHeightAnimation));
        public static readonly DependencyProperty ToProperty = DependencyProperty.Register("To", typeof(double), typeof(RowDefinitionHeightAnimation));

        public double From
        {
            get => (double)GetValue(FromProperty);
            set => SetValue(FromProperty, value);
        }

        public double To
        {
            get => (double)GetValue(ToProperty);
            set => SetValue(ToProperty, value);
        }

        public override Type TargetPropertyType => typeof(GridLength);

        protected override Freezable CreateInstanceCore() => new RowDefinitionHeightAnimation();

        public override object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
        {
            double fromValue = From;
            double toValue = To;
            double progress = animationClock.CurrentProgress.Value;
            double newValue = fromValue + (toValue - fromValue) * progress;
            return new GridLength(newValue, GridUnitType.Pixel);
        }
    }
}
