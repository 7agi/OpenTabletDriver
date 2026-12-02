using System;
using System.Threading.Tasks;
using Eto.Forms;
using OpenTabletDriver.UX.Controls.Output.Area;
using OpenTabletDriver.UX.Controls.Utilities;
using OpenTabletDriver.UX.Windows;

namespace OpenTabletDriver.UX.Controls.Output
{
    public class TabletAreaEditor : RotationAreaEditor
    {
        public TabletAreaEditor()
        {
            this.ToolTip = "You can right click the area editor to enable aspect ratio locking (to the display or to the current tablet ratio), adjust alignment, or resize the area.";
        }

        private BooleanCommand? lockArCmd, lockTabletArCmd, areaClippingCmd, ignoreOutsideAreaCmd;
        private bool lockAspectRatio, lockTabletAspectRatio, areaClipping, ignoreOutsideArea;

        public event EventHandler<EventArgs>? LockAspectRatioChanged;
        public event EventHandler<EventArgs>? LockTabletAspectRatioChanged;
        public event EventHandler<EventArgs>? AreaClippingChanged;
        public event EventHandler<EventArgs>? IgnoreOutsideAreaChanged;

        protected virtual void OnLockAspectRatioChanged() => LockAspectRatioChanged?.Invoke(this, new EventArgs());
        protected virtual void OnLockTabletAspectRatioChanged() => LockTabletAspectRatioChanged?.Invoke(this, new EventArgs());
        protected virtual void OnAreaClippingChanged() => AreaClippingChanged?.Invoke(this, new EventArgs());
        protected virtual void OnIgnoreOutsideAreaChanged() => IgnoreOutsideAreaChanged?.Invoke(this, new EventArgs());

        public bool LockAspectRatio
        {
            set
            {
                this.lockAspectRatio = value;
                this.OnLockAspectRatioChanged();
            }
            get => this.lockAspectRatio;
        }

        public bool LockTabletAspectRatio
        {
            set
            {
                this.lockTabletAspectRatio = value;
                this.OnLockTabletAspectRatioChanged();
            }
            get => this.lockTabletAspectRatio;
        }

        public bool AreaClipping
        {
            set
            {
                this.areaClipping = value;
                this.OnAreaClippingChanged();
            }
            get => this.areaClipping;
        }

        public bool IgnoreOutsideArea
        {
            set
            {
                this.ignoreOutsideArea = value;
                this.OnIgnoreOutsideAreaChanged();
            }
            get => this.ignoreOutsideArea;
        }

        public BindableBinding<TabletAreaEditor, bool> LockAspectRatioBinding
        {
            get
            {
                return new BindableBinding<TabletAreaEditor, bool>(
                    this,
                    c => c.LockAspectRatio,
                    (c, v) => c.LockAspectRatio = v,
                    (c, h) => c.LockAspectRatioChanged += h,
                    (c, h) => c.LockAspectRatioChanged -= h
                );
            }
        }

        public BindableBinding<TabletAreaEditor, bool> LockTabletAspectRatioBinding
        {
            get
            {
                return new BindableBinding<TabletAreaEditor, bool>(
                    this,
                    c => c.LockTabletAspectRatio,
                    (c, v) => c.LockTabletAspectRatio = v,
                    (c, h) => c.LockTabletAspectRatioChanged += h,
                    (c, h) => c.LockTabletAspectRatioChanged -= h
                );
            }
        }

        public BindableBinding<TabletAreaEditor, bool> AreaClippingBinding
        {
            get
            {
                return new BindableBinding<TabletAreaEditor, bool>(
                    this,
                    c => c.AreaClipping,
                    (c, v) => c.AreaClipping = v,
                    (c, h) => c.AreaClippingChanged += h,
                    (c, h) => c.AreaClippingChanged -= h
                );
            }
        }

        public BindableBinding<TabletAreaEditor, bool> IgnoreOutsideAreaBinding
        {
            get
            {
                return new BindableBinding<TabletAreaEditor, bool>(
                    this,
                    c => c.IgnoreOutsideArea,
                    (c, v) => c.IgnoreOutsideArea = v,
                    (c, h) => c.IgnoreOutsideAreaChanged += h,
                    (c, h) => c.IgnoreOutsideAreaChanged -= h
                );
            }
        }

        protected override void CreateMenu()
        {
            base.CreateMenu();

            base.ContextMenu.Items.AddSeparator();

            lockArCmd = new BooleanCommand
            {
                MenuText = "Lock aspect ratio"
            };

            lockTabletArCmd = new BooleanCommand
            {
                MenuText = "Lock tablet area aspect ratio",
                ToolTip = "Keeps the tablet area at its current width/height ratio, so changing the width or height scales the other."
            };

            areaClippingCmd = new BooleanCommand
            {
                MenuText = "Clamp input outside area"
            };

            ignoreOutsideAreaCmd = new BooleanCommand
            {
                MenuText = "Ignore input outside area"
            };

            base.ContextMenu.Items.AddRange(
                new Command[]
                {
                    lockArCmd,
                    lockTabletArCmd,
                    areaClippingCmd,
                    ignoreOutsideAreaCmd
                }
            );

            base.ContextMenu.Items.AddSeparator();

            base.ContextMenu.Items.Add(
                new ActionCommand
                {
                    MenuText = "Convert area...",
                    Action = async () => await ConvertAreaDialog()
                }
            );

            lockArCmd.CheckedBinding.Cast<bool>().Bind(LockAspectRatioBinding);
            lockTabletArCmd.CheckedBinding.Cast<bool>().Bind(LockTabletAspectRatioBinding);
            areaClippingCmd.CheckedBinding.Cast<bool>().Bind(AreaClippingBinding);
            ignoreOutsideAreaCmd.CheckedBinding.Cast<bool>().Bind(IgnoreOutsideAreaBinding);
        }

        private async Task ConvertAreaDialog()
        {
            var converter = new AreaConverterDialog
            {
                DataContext = base.Area
            };
            await converter.ShowModalAsync(base.ParentWindow);
        }
    }
}
