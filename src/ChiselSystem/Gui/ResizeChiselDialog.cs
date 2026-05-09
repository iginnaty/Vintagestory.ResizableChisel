using ChiselCursorSize.ChiselSystem;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using System.Collections.Generic;
using System;
using VSSurvivalMod.Systems.ChiselModes;
using Vintagestory.GameContent;

namespace ChiselCursorSize.ChiselSystem.Gui
{
    public class ResizeChiselDialog : Vintagestory.API.Client.GuiDialog
    {
        public static readonly string KeyCode = "resizechiselcursor";
        public static readonly Vintagestory.API.Client.GlKeys HotKey = Vintagestory.API.Client.GlKeys.R;
        public override string ToggleKeyCombinationCode => KeyCode;

        private static readonly double DefaultLabelWidth = 80.0d;
        private static readonly double DefaultDropdownWidth = 160.0d;
        private static readonly double DefaultSliderWidth = 200.0d;
        private static readonly double DefaultLineHeight = 1.5d * Vintagestory.API.Client.GuiStyle.ElementToDialogPadding;

        private Vec3i CursorSize = new( 8, 8, 8 );

        private Vintagestory.API.Common.ActionConsumable<Vec3i> CursorSizeChageEvent;

        public ResizeChiselDialog(Vintagestory.API.Client.ICoreClientAPI api)
            : base(api)
        {
            this.CursorSizeChageEvent = ((Vec3i cursorSize) => { return false; });
        }

        public void LoadCursorSize(Vintagestory.API.MathTools.Vec3i defaultState)
        {
            this.CursorSize.Set(defaultState);
        }

        public override void OnGuiOpened()
        {
            this.SetupDialog();
        }

        private void BuildDrowpdown(string labelText, string[] ids, string[] values, ElementBounds origin, SelectionChangedDelegate callback)
        {
            Vintagestory.API.Client.GuiElementStaticText label = new(
                this.SingleComposer.Api,
                labelText,
                EnumTextOrientation.Right,
                origin
                    .FlatCopy()
                    .WithFixedWidth(ResizeChiselDialog.DefaultLabelWidth)
                ,
                CairoFont.WhiteSmallText()
            );

            Vintagestory.API.Client.GuiElementDropDown dropdown = new(
                this.SingleComposer.Api,
                ids,
                values,
                -1,
                callback,
                label.Bounds
                    .RightCopy(Vintagestory.API.Client.GuiStyle.ElementToDialogPadding, 0)
                    .WithFixedWidth(ResizeChiselDialog.DefaultDropdownWidth)
                ,
                CairoFont.WhiteSmallText(),
                false
            );

            this.SingleComposer.AddStaticElement(label);
            this.SingleComposer.AddInteractiveElement(dropdown);
        }

        private void BuildSlider(string labelText, ElementBounds origin, ActionConsumable<int> callback, int currentValue = 1)
        {
            ElementBounds
                labelBounds = origin
                    .FlatCopy()
                    .WithFixedWidth(ResizeChiselDialog.DefaultLabelWidth),
                sliderBounds = labelBounds
                    .RightCopy(15, 0)
                    .WithFixedWidth(1.5d * ResizeChiselDialog.DefaultSliderWidth)
            ;

            Vintagestory.API.Client.GuiElementStaticText label = new(
                this.SingleComposer.Api,
                labelText,
                EnumTextOrientation.Right,
                labelBounds,
                CairoFont.WhiteSmallText()
            );

            GuiElementSlider slider = new(
                this.SingleComposer.Api,
                callback,
                sliderBounds
            );

            slider.SetValues(currentValue, 1, 16, 1, " " + Lang.Get("chiselcursorsize:unit-voxel"));

            this.SingleComposer.AddStaticElement(label, null);
            this.SingleComposer.AddInteractiveElement(slider, null);
        }


        private void SetupDialog()
        {
            Vintagestory.API.Client.ElementBounds
                dialogBounds = Vintagestory.API.Client.ElementStdBounds.AutosizedMainDialog
                    .WithAlignment(Vintagestory.API.Client.EnumDialogArea.CenterMiddle),
                contentBounds = ElementBounds.Fixed(0, 40, 500, 200),
                backgroundBounds = Vintagestory.API.Client.ElementBounds.Fill
                    .WithFixedPadding(Vintagestory.API.Client.GuiStyle.ElementToDialogPadding)
            ;

            backgroundBounds.BothSizing = Vintagestory.API.Client.ElementSizing.FitToChildren;
            backgroundBounds.WithChildren(contentBounds);

            this.SingleComposer = this.capi.Gui.CreateCompo("chiselcursorsize-dialog", dialogBounds)
                .AddShadedDialogBG(backgroundBounds)
                .AddDialogTitleBar(Lang.Get("chiselcursorsize:dialog-title"), OnTitleBarCloseClicked)
            ;

            string[] dropdownCodes = { "plane" };
            string[] dropdownLabels = { Lang.Get("chiselcursorsize:dialog-preset-option-plane") };

            ElementBounds cursorPosition = ElementBounds
                .Fixed(
                    Vintagestory.API.Client.GuiStyle.ElementToDialogPadding,
                    Vintagestory.API.Client.GuiStyle.TitleBarHeight + Vintagestory.API.Client.GuiStyle.ElementToDialogPadding,
                    0,
                    Vintagestory.API.Client.GuiStyle.ElementToDialogPadding
                )
            ;
            
            this.BuildDrowpdown(
                Lang.Get("chiselcursorsize:dialog-preset-label"),
                dropdownCodes,
                dropdownLabels,
                cursorPosition,
                new SelectionChangedDelegate(this.OnPresetSelect)
            );
            cursorPosition = cursorPosition.BelowCopy(0, ResizeChiselDialog.DefaultLineHeight);
            this.BuildSlider(
                Lang.Get("chiselcursorsize:dialog-axis-x"),
                cursorPosition,
                (ActionConsumable<int>)this.OnXSliderNewValue,
                this.CursorSize.X
            );
            cursorPosition = cursorPosition.BelowCopy(0, ResizeChiselDialog.DefaultLineHeight);
            this.BuildSlider(
                Lang.Get("chiselcursorsize:dialog-axis-y"),
                cursorPosition,
                (ActionConsumable<int>)this.OnYSliderNewValue,
                this.CursorSize.Y
            );
            cursorPosition = cursorPosition.BelowCopy(0, ResizeChiselDialog.DefaultLineHeight);
            this.BuildSlider(
                Lang.Get("chiselcursorsize:dialog-axis-z"),
                cursorPosition,
                (ActionConsumable<int>)this.OnZSliderNewValue,
                this.CursorSize.Z
            );

            this.SingleComposer.Compose();
        }

        private void OnTitleBarCloseClicked()
        {
            TryClose();
        }

        private void OnPresetSelect(string code, bool selected)
        {
            return;
        }

        private bool OnXSliderNewValue(int newValue)
        {
            this.CursorSize.X = newValue;
            return this.CursorSizeChageEvent(this.CursorSize);
        }
        private bool OnYSliderNewValue(int newValue)
        {
            this.CursorSize.Y = newValue;
            return this.CursorSizeChageEvent(this.CursorSize);
        }
        private bool OnZSliderNewValue(int newValue)
        {
            this.CursorSize.Z = newValue;
            return this.CursorSizeChageEvent(this.CursorSize);
        }

        public void RegisterCursorSizeChangeListener(Vintagestory.API.Common.ActionConsumable<Vec3i> callback)
        {
            this.CursorSizeChageEvent = callback;
        }
    }
}
