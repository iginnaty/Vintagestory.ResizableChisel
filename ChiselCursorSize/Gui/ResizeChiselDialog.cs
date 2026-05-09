using ChiselCursorSize.ChiselSystem;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;

namespace ChiselCursorSize.Gui
{
    public class ResizeChiselDialog : Vintagestory.API.Client.GuiDialog
    {
        public static readonly string KeyCode = "resizechiselcursor";
        private static readonly double DefaultWidth = 120.0d;
        public override string ToggleKeyCombinationCode => KeyCode;

        public ResizeChiselDialog(Vintagestory.API.Client.ICoreClientAPI api)
            : base(api)
        {
            this.SetupDialog();
        }

        private void BuildDrowpdown(string labelKey, string[] ids, string[] values, Vec2d origin, SelectionChangedDelegate callback)
        {
            Vintagestory.API.Client.GuiElementStaticText label = new(
                this.SingleComposer.Api,
                Lang.Get(labelKey),
                EnumTextOrientation.Right,
                ElementBounds
                    .Fixed(
                        origin.X,
                        origin.Y,
                        0,
                        Vintagestory.API.Client.GuiStyle.ElementToDialogPadding
                    )
                    .WithFixedWidth(ResizeChiselDialog.DefaultWidth)
                ,
                CairoFont.WhiteSmallText()
            );

            Vintagestory.API.Client.GuiElementDropDown dropdown = new(
                this.SingleComposer.Api,
                ids,
                values,
                0,
                callback,
                label.Bounds
                    .RightCopy(Vintagestory.API.Client.GuiStyle.ElementToDialogPadding)
                    .WithFixedWidth(ResizeChiselDialog.DefaultWidth)
                ,
                CairoFont.WhiteSmallText(),
                false
            );

            this.SingleComposer.AddStaticElement(label);
            this.SingleComposer.AddInteractiveElement(dropdown);
        }

        private void BuildSlider(string labelKey, Vec2d origin, ActionConsumable<int> callback)
        {
            ElementBounds
                labelBounds = ElementBounds
                    .Fixed((int)origin.X, (int)origin.Y)
                    .WithFixedWidth(ResizeChiselDialog.DefaultWidth),
                sliderBounds = labelBounds
                    .RightCopy(15, 1)
                    .WithFixedWidth(1.5d * ResizeChiselDialog.DefaultWidth),
                buttonBounds = sliderBounds
                    .RightCopy(15, -4)
                    .WithFixedSize(Vintagestory.API.Client.GuiStyle.ElementToDialogPadding, Vintagestory.API.Client.GuiStyle.ElementToDialogPadding)
                    .WithFixedPadding(4, 4)
            ;

            Vintagestory.API.Client.GuiElementStaticText label = new(
                this.SingleComposer.Api,
                Lang.Get(labelKey),
                EnumTextOrientation.Right,
                ElementBounds
                    .Fixed(
                        origin.X,
                        origin.Y,
                        0,
                        Vintagestory.API.Client.GuiStyle.ElementToDialogPadding
                    )
                    .WithFixedWidth(ResizeChiselDialog.DefaultWidth)
                ,
                CairoFont.WhiteSmallText()
            );

            GuiElementSlider slider = new(
                this.SingleComposer.Api,
                callback,
                sliderBounds
            );

            this.SingleComposer.AddStaticElement(label);
            this.SingleComposer.AddInteractiveElement(slider);
        }

        private void SetupDialog()
        {
            Vintagestory.API.Client.ElementBounds
                dialogBounds = Vintagestory.API.Client.ElementStdBounds.AutosizedMainDialog
                    .WithAlignment(Vintagestory.API.Client.EnumDialogArea.CenterMiddle),
                contentBounds = ElementBounds.Fixed(0, 40, 300, 100),
                backgroundBounds = Vintagestory.API.Client.ElementBounds.Fill
                    .WithFixedPadding(Vintagestory.API.Client.GuiStyle.ElementToDialogPadding)
            ;

            backgroundBounds.BothSizing = Vintagestory.API.Client.ElementSizing.FitToChildren;
            backgroundBounds.WithChildren(contentBounds);

            //Using the composer will actually create the dialog itself using the bounds supplied.
            this.SingleComposer = this.capi.Gui.CreateCompo(Lang.Get("resizechisel-dialog-title"), dialogBounds)
                //add the background...
                .AddShadedDialogBG(backgroundBounds)
                //now the title bar... We also need to register an event for when the X is clicked on the UI menu.
                .AddDialogTitleBar("Resize Chisel Cursor", OnTitleBarCloseClicked)
            ;

            string[] dropdownCodes = { "ab" };
            string[] dropdownLabels = { "resizechisel-dialog-preset-option-plane" };

            this.BuildDrowpdown(
                "resizechisel-dialog-preset-label",
                dropdownCodes,
                dropdownLabels,
                this.GetLineCoords(1),
                new SelectionChangedDelegate(this.OnSelectPreset)
            );
            this.BuildSlider(
                "resizechisel-dialog-axis-x",
                this.GetLineCoords(2),
                new ActionConsumable<int>(OnNewSliderValue)
            );

            this.SingleComposer.Compose();
        }

        private void OnTitleBarCloseClicked()
        {
            TryClose();
        }

        private void OnSelectPreset(string code, bool selected)
        {
            return;
        }

        private bool OnNewSliderValue(int value)
        {
            return false;
        }

        private Vec2d GetLineCoords(int line)
        {
            return new Vec2d(
                Vintagestory.API.Client.GuiStyle.ElementToDialogPadding,
                Vintagestory.API.Client.GuiStyle.ElementToDialogPadding * line + Vintagestory.API.Client.GuiStyle.TitleBarHeight
            );
        }
    }
}
