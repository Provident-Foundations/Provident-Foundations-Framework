using Provident.Foundations.Abstractions;
using System.ComponentModel;

namespace Provident.Foundations.WinForms.Controls.Inheritable
{
    /// <summary>
    /// Provides a base control class definition for controls that are used
    /// to edit business objects.
    /// </summary>
    public class EditorControlBase : ProvidentControlBase
    {
        #region Public Events
        /// <summary>
        /// Occurs when the control contains unsaved changes or the control's
        /// changes have been saved and the control is no longer dirty.
        /// </summary>
        public event EventHandler NeedsSavingChanged;
        #endregion

        #region Private Member Declarations
        /// <summary>
        /// Unsaved changes flag.
        /// </summary>
        private bool _isDirty;

        /// <summary>
        /// Is busy flag.
        /// </summary>
        private bool _isBusy;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public EditorControlBase() : base()
        {
            VisualStylesMode = VisualStylesMode.Latest;
        }
        /// <summary>
        /// Disposes of underlying managed and unmanaged instances.
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets a value indicting whether the control is busy performing work.
        /// </summary>
        /// <value>
        /// <b>true</b> if the control is busy; otherwise, <b>false</b>.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual bool IsBusy
        {
            get => _isBusy;
            protected set
            {
                _isBusy = value;
                Cursor = value ? Cursors.WaitCursor : Cursors.Default;
            }
        }

        /// <summary>
        /// Gets a value indicating whether or not there are changes that need to be saved.
        /// </summary>
        /// <value>
        /// <b>true</b> if there are changes that need to be saved; otherwise, <b>false</b>.
        /// </value>
        [Browsable(false),
         DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HasChanges
        {
            get
            {
                if (DesignMode)
                    return false;

                if (Instance is null)
                {
                    return _isDirty;
                }
                return Instance.HasUnsavedChanges;
            }
            set
            {
                if (Instance is null && value != _isDirty)
                {
                    OnNeedsSavingChanged(EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets the reference to the underlying business object as an <see cref="IBusiness"/> implementor.
        /// </summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IBusiness? Instance { get => GetBusinessObjectReference(); }

        /// <summary>
        /// Gets a value indicating whether the underlying instance's property values are valid.
        /// </summary>
        /// <value>
        /// <b>true</b> if the content on the control is valid; otherwise, 
        /// returns <b>false</b>.
        /// </value>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsValid
        {
            get
            {
                if (DesignMode)
                    return true;

                if (Instance is null)
                {
                    return true;
                }
                return Instance.IsValid;
            }
        }

        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Marks the control as having unsaved changes.
        /// </summary>
        protected virtual void MarkDirty() => HasChanges = true;

        /// <summary>
        /// Marks the control as having unsaved changes.
        /// </summary>
        protected void MarkClean() => HasChanges = false;

        /// <summary>
        /// When overridden in a child class, gets the reference to the underlying business object.
        /// </summary>
        /// <returns>
        /// The underlying object instance cast as <see cref="IBusiness"/>, or <b>null</b>.
        /// </returns>
        protected virtual IBusiness? GetBusinessObjectReference()
        {
            return null;
        }

        /// <summary>
        /// Gets the reference to the underlying business object.
        /// </summary>
        /// <returns>
        /// The underlying object instance cast as <see cref="IBusiness"/>, or <b>null</b>.
        /// </returns>
        protected virtual void SetBusinessObjectReference(IBusiness? instance)
        {
        }

        /// <summary>
        /// Populates the control instance from the underlying business object.
        /// </summary>
        protected virtual void PopulateControlData()
        {
        }

        /// <summary>
        /// Saves any changes to the underlying object instance,
        /// </summary>
        protected virtual void SaveChangesToEditInstance()
        {
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// 
        /// </summary>
        public void SaveChanges()
        {
            SaveChangesToEditInstance();
        }
        #endregion

        #region Private Event Methods
        /// <summary>
        /// Raises the <see cref="NeedsSavingChanged"/> event.
        /// </summary>
        /// <param name="e">
        /// The <see cref="EventArgs"/> instance containing the event data.
        /// </param>
        private void OnNeedsSavingChanged(EventArgs e)
        {
            try
            {
                NeedsSavingChanged?.Invoke(this, e);
            }
            catch
            {
            }
        }
        #endregion

        #region
        #endregion

    }
}
