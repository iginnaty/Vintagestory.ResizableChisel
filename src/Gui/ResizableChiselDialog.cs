
namespace ResizableChisel.Gui
{
    public class Dialog : Vintagestory.API.Client.GuiDialog
    {
        public static readonly Vintagestory.API.Client.GlKeys HotKey = Vintagestory.API.Client.GlKeys.R;
        public static string ToggleKeyCode = ResizableChisel.Mod.Key + "-opendialog";
        public override string ToggleKeyCombinationCode => ResizableChisel.Gui.Dialog.ToggleKeyCode;

        protected static readonly double DefaultLabelWidth = 80.0d;
        protected static readonly double DefaultDropdownWidth = 160.0d;
        protected static readonly double DefaultSliderWidth = 200.0d;
        protected static readonly double DefaultLineHeight = 1.5d * Vintagestory.API.Client.GuiStyle.ElementToDialogPadding;

        protected ResizableChisel.Cursor.ChiselCursor Cursor = new();

        protected Vintagestory.API.Common.ActionConsumable<ResizableChisel.Cursor.ChiselCursor> CursorSizeChageEvent;

        public Dialog(Vintagestory.API.Client.ICoreClientAPI clientAPI)
            : base(clientAPI)
        {
            this.CursorSizeChageEvent = ((ResizableChisel.Cursor.ChiselCursor cursor) => { return false; });
        }

        public void UpdateCursorState(ResizableChisel.Cursor.ChiselCursor cursor)
        {
            this.Cursor = cursor;
        }

        public override void OnGuiOpened()
        {
            this.SetupDialog();
        }

        protected void BuildDrowpdown(string labelText, string[] ids, string[] values, Vintagestory.API.Client.ElementBounds origin, Vintagestory.API.Client.SelectionChangedDelegate callback)
        {
            Vintagestory.API.Client.GuiElementStaticText label = new(
                this.SingleComposer.Api,
                labelText,
                Vintagestory.API.Client.EnumTextOrientation.Right,
                origin
                    .FlatCopy()
                    .WithFixedWidth(ResizableChisel.Gui.Dialog.DefaultLabelWidth)
                ,
                Vintagestory.API.Client.CairoFont.WhiteSmallText()
            );

            Vintagestory.API.Client.GuiElementDropDown dropdown = new(
                this.SingleComposer.Api,
                ids,
                values,
                -1,
                callback,
                label.Bounds
                    .RightCopy(Vintagestory.API.Client.GuiStyle.ElementToDialogPadding, 0)
                    .WithFixedWidth(ResizableChisel.Gui.Dialog.DefaultDropdownWidth)
                ,
                Vintagestory.API.Client.CairoFont.WhiteSmallText(),
                false
            );

            this.SingleComposer.AddStaticElement(label);
            this.SingleComposer.AddInteractiveElement(dropdown);
        }

        protected void BuildSlider(string labelText, Vintagestory.API.Client.ElementBounds origin, Vintagestory.API.Common.ActionConsumable<int> callback, int currentValue = 1)
        {
            Vintagestory.API.Client.ElementBounds
                labelBounds = origin
                    .FlatCopy()
                    .WithFixedWidth(ResizableChisel.Gui.Dialog.DefaultLabelWidth),
                sliderBounds = labelBounds
                    .RightCopy(15, 0)
                    .WithFixedWidth(1.5d * ResizableChisel.Gui.Dialog.DefaultSliderWidth)
            ;

            Vintagestory.API.Client.GuiElementStaticText label = new(
                this.SingleComposer.Api,
                labelText,
                Vintagestory.API.Client.EnumTextOrientation.Right,
                labelBounds,
                Vintagestory.API.Client.CairoFont.WhiteSmallText()
            );

            Vintagestory.API.Client.GuiElementSlider slider = new(
                this.SingleComposer.Api,
                callback,
                sliderBounds
            );

            slider.SetValues(currentValue, 1, 16, 1, " " + Vintagestory.API.Config.Lang.Get(ResizableChisel.Mod.Key + ":unit-voxel"));

            this.SingleComposer.AddStaticElement(label, null);
            this.SingleComposer.AddInteractiveElement(slider, null);
        }

        protected void SetupDialog()
        {
            Vintagestory.API.Client.ElementBounds
                dialogBounds = Vintagestory.API.Client.ElementStdBounds.AutosizedMainDialog
                    .WithAlignment(Vintagestory.API.Client.EnumDialogArea.CenterMiddle),
                contentBounds = Vintagestory.API.Client.ElementBounds.Fixed(0, 40, 500, 200),
                backgroundBounds = Vintagestory.API.Client.ElementBounds.Fill
                    .WithFixedPadding(Vintagestory.API.Client.GuiStyle.ElementToDialogPadding)
            ;

            backgroundBounds.BothSizing = Vintagestory.API.Client.ElementSizing.FitToChildren;
            backgroundBounds.WithChildren(contentBounds);

            this.SingleComposer = this.capi.Gui.CreateCompo(ResizableChisel.Mod.Key + "-dialog", dialogBounds);
            Vintagestory.API.Client.GuiComposerHelpers.AddShadedDialogBG(this.SingleComposer, backgroundBounds);
            Vintagestory.API.Client.GuiComposerHelpers.AddDialogTitleBar(this.SingleComposer, Vintagestory.API.Config.Lang.Get(ResizableChisel.Mod.Key + ":dialog-title"), OnTitleBarCloseClicked);

            string[] dropdownCodes = { "plane" };
            string[] dropdownLabels = { Vintagestory.API.Config.Lang.Get(ResizableChisel.Mod.Key + ":dialog-preset-option-plane") };

            Vintagestory.API.Client.ElementBounds cursorPosition = Vintagestory.API.Client.ElementBounds
                .Fixed(
                    Vintagestory.API.Client.GuiStyle.ElementToDialogPadding,
                    Vintagestory.API.Client.GuiStyle.TitleBarHeight + Vintagestory.API.Client.GuiStyle.ElementToDialogPadding,
                    0,
                    Vintagestory.API.Client.GuiStyle.ElementToDialogPadding
                )
            ;
            
            this.BuildDrowpdown(
                Vintagestory.API.Config.Lang.Get(ResizableChisel.Mod.Key + ":dialog-preset-label"),
                dropdownCodes,
                dropdownLabels,
                cursorPosition,
                new Vintagestory.API.Client.SelectionChangedDelegate(this.OnPresetSelect)
            );
            cursorPosition = cursorPosition.BelowCopy(0, ResizableChisel.Gui.Dialog.DefaultLineHeight);
            this.BuildSlider(
                Vintagestory.API.Config.Lang.Get(ResizableChisel.Mod.Key + ":dialog-axis-x"),
                cursorPosition,
                (Vintagestory.API.Common.ActionConsumable<int>)this.OnXSliderNewValue,
                this.Cursor.Selection.X
            );
            cursorPosition = cursorPosition.BelowCopy(0, ResizableChisel.Gui.Dialog.DefaultLineHeight);
            this.BuildSlider(
                Vintagestory.API.Config.Lang.Get(ResizableChisel.Mod.Key + ":dialog-axis-y"),
                cursorPosition,
                (Vintagestory.API.Common.ActionConsumable<int>)this.OnYSliderNewValue,
                this.Cursor.Selection.Y
            );
            cursorPosition = cursorPosition.BelowCopy(0, ResizableChisel.Gui.Dialog.DefaultLineHeight);
            this.BuildSlider(
                Vintagestory.API.Config.Lang.Get(ResizableChisel.Mod.Key + ":dialog-axis-z"),
                cursorPosition,
                (Vintagestory.API.Common.ActionConsumable<int>)this.OnZSliderNewValue,
                this.Cursor.Selection.Z
            );

            this.SingleComposer.Compose();
        }

        protected void OnTitleBarCloseClicked()
        {
            TryClose();
        }

        protected void OnPresetSelect(string code, bool selected)
        {
            return;
        }

        protected bool OnXSliderNewValue(int newValue)
        {
            this.Cursor.Selection.X = newValue;
            return this.CursorSizeChageEvent(this.Cursor);
        }
        protected bool OnYSliderNewValue(int newValue)
        {
            this.Cursor.Selection.Y = newValue;
            return this.CursorSizeChageEvent(this.Cursor);
        }
        protected bool OnZSliderNewValue(int newValue)
        {
            this.Cursor.Selection.Z = newValue;
            return this.CursorSizeChageEvent(this.Cursor);
        }

        public void RegisterCursorSizeChangeListener(Vintagestory.API.Common.ActionConsumable<ResizableChisel.Cursor.ChiselCursor> callback)
        {
            this.CursorSizeChageEvent = callback;
        }
    }
}
