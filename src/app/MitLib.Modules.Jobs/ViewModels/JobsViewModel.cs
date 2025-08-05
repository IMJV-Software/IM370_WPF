// --------------------------------------------------------------------------------------------------------------------
// <copyright file="JobsViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The jobs view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Jobs.ViewModels
{
    using Infrastructure.Models;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Utility.IniFiles;
    using System;
    using System.ComponentModel.Composition;
    using System.Linq;
    using GlobalSingleton;
    using GlobalSingleton.ProcessFlow;
    using MitLib.Infrastructure.Enums.SecsgemEnums;

    /// <summary>
    /// The Jobs view model
    /// </summary>
    [Export]
    public class JobsViewModel : ViewModelBase, IActiveAware
    {
        #region Constructors and Destructors

        [ImportingConstructor]
        public JobsViewModel(IEventAggregator _eventAggregator, IRecipeHandler _recipeHandler)
        {
            //this.service = _service; //Jannex
            recipeHandler = _recipeHandler;
            this.eventAggregator = _eventAggregator;
            AssignEvents();
        }

        #endregion Constructors and Destructors



        #region Fields

        /// <summary>
        /// Load config ini
        /// </summary>
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        /// Recipe handler
        /// </summary>
        private readonly IRecipeHandler recipeHandler;

        #endregion Fields

        #region Active Page Properties and function

        public event EventHandler IsActiveChanged;

        public bool IsActive { get; set; }

        #endregion Active Page Properties and function

        #region Private Methods

        //Events
        ///// <summary>
        ///// Initialization done event
        ///// </summary>
        ///// <param name="input"></param>
        //private void OnInitializationDone(bool input)
        //{
        //    LoadRecipe(RunTimeData.GetRecipeName(), false);
        //}

        /// <summary>
        /// Machine Control Message Received event
        /// </summary>
        /// <param name="wp"></param>
        private void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
                LoadRecipe(RunTimeData.GetRecipeName(), false);
        }

        /// <summary>
        /// Receive remote command LOTSTART and LOTEND event
        /// </summary>
        /// <param name="remotecmdname"></param>
        private void OnReceiveRemotecommand(string remotecmdname)
        {
            if (remotecmdname == RemoteCommandString.RMD_PPSELECT)
            {
                if (!GlobalSingleton.Instance.getProcessFlow().getProcessHandshake(ProcessFlowBase.ProcessHandshakeEnum.eQUERY_RECIPE_DONE))
                {
                    this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remotecmdname, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));
                  //  this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.RmtCmdRejectEvent);
                    MessageBoxView msgbox = new MessageBoxView("Recipe Not Yet Uploaded to Host!");
                    msgbox.ShowDialog();
                    return;
                }
                else if (!GlobalSingleton.Instance.getProcessFlow().getProcessHandshake(ProcessFlowBase.ProcessHandshakeEnum.eCARRIER_GRANTED))
                {
                    this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remotecmdname, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));

                   // this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.RmtCmdRejectEvent);
                    MessageBoxView msgbox = new MessageBoxView("Carrier Id Not Yet Scanned!");
                    msgbox.ShowDialog();
                    return;
                }

                IniFile toHandlerIni = new IniFile(IniConstData.TOHANDLER_INI);
                string recipename = toHandlerIni.GetString(remotecmdname, "RecipeName", "");
                if (recipename == "")
                {
                    this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remotecmdname, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));

                  //  this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.RmtCmdRejectEvent);
                    MessageBoxView msgbox = new MessageBoxView("Empty Recipe Name from Host!");
                    msgbox.ShowDialog();
                    return;
                }

                if (RunTimeData.IsLotOpened())
                {
                    this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remotecmdname, (int)SECSGEM_REMOTEACK.EQUIP_REJECT));

                   // this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.RmtCmdRejectEvent);

                    MessageBoxView msgbox = new MessageBoxView("Lot had already opened!\nPlease close the lot before load recipe!");
                    msgbox.ShowDialog();
                    return;
                }
                this.eventAggregator.GetEvent<SecsGemSendRemoteCommandAckEvent>().Publish(new Tuple<string, int>(remotecmdname, (int)SECSGEM_REMOTEACK.ACCEPT));
              //  this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.RmtCmdAcceptEvent);

                this.eventAggregator.GetEvent<SecsGemVidEvent>().Publish(new Tuple<int, int, string>(Gemcppbase.Recipe_Name, SecsGemConstData.S2_A, recipename));

                if (!LoadRecipe(recipename, true))
                {
                    this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.PPSelectedFailEvent);
                    this.eventAggregator.GetEvent<RecipePPSelectLoadDoneEvent>().Publish((int)MessageConstantData.CUSTOM_MSG_RES_ENUM.CUSTOM_MSG_RES_FAIL);
                }
                else
                {
                    this.eventAggregator.GetEvent<SecsGemSendEvent>().Publish(Gemcppbase.PPSelectedEvent);
                    this.eventAggregator.GetEvent<RecipePPSelectLoadDoneEvent>().Publish((int)MessageConstantData.CUSTOM_MSG_RES_ENUM.CUSTOM_MSG_RES_PASS);
                }

                GlobalSingleton.Instance.getProcessFlow().setProcessHandshake(ProcessFlowBase.ProcessHandshakeEnum.ePPSELECTED, true);
                
            }
        }

        //Others
        /// <summary>
        /// Assign events
        /// </summary>
        private void AssignEvents()
        {
            this.eventAggregator.GetEvent<SecsGemRemoteCmdReceivedEvent>().Subscribe(OnReceiveRemotecommand, ThreadOption.UIThread);
            //this.eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(OnMachineControlMessageReceived, ThreadOption.UIThread);
        }

        /// <summary>
        /// load recipe
        /// </summary>
        /// <param name="recipename"></param>
        private bool LoadRecipe(string recipename, bool bloadfromhost)
        {
            RecipeData recipedata = new RecipeData();

            if (!recipeHandler.LoadRecipe(recipename))
            {
                if (bloadfromhost)
                {
                    bool bImportFromZip = configIni.GetBool("SECSGEM", "RecipeLoadFromzip", "TRUE", true);
                    if (configIni.GetString(IniConstData.WAFER_MAP_FILE_SECTION_NAME, "Customer", "STM") == "INARI" && (configIni.GetBool("SECSGEM", "SecsGemCapable", "0", true)))
                        bImportFromZip = false;
                    if (bImportFromZip)
                    {
                        recipedata.RecipeName = recipename;
                    }
                    else
                    {
                        MessageBoxView msgbox = new MessageBoxView("Recipe Name from Host is not inside the handler database!");
                        msgbox.ShowDialog();
                        return false;
                    }
                }
                else
                {
                    var recipes = recipeHandler.GetAllRecipe().ToList();
                    if (recipes.Count > 0)
                    {
                        recipeHandler.LoadRecipe(((RecipeData)recipes[0]).RecipeName);
                        recipedata = (RecipeData)recipeHandler.GetRecipeData();
                    }
                    else
                    {
                        MessageBoxView msgbox = new MessageBoxView("No Recipe Found in Database");
                        msgbox.ShowDialog();
                        return false;
                    }
                }
            }
            else
            {
                recipedata = (RecipeData)recipeHandler.GetRecipeData();
            }

            this.eventAggregator.GetEvent<RecipeLoadRequestEvent>().Publish(recipedata);
            return true;
        }

        #endregion Private Methods

    }
}
