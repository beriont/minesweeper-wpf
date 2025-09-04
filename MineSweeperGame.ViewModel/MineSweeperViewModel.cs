using MineSweeperGame.Model;
using MineSweeperGame.Persistence;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeperGame.ViewModel
{
    public class MineSweeperViewModel : ViewModelBase
    {
        #region Private fields

        private IMineSweeperModel _model;
        private String _currentPlayerText = "";
        private Boolean _smallTableSize = true;
        private Boolean _mediumTableSize = false;
        private Boolean _largeTableSize = false;
        private Int32 _currentSize = 6;
        private Int32 _oneTileSize = 120;

        #endregion

        #region Public properties

        public String CurrentPlayerText
        {
            get { return _currentPlayerText; }
            set
            {
                if (_currentPlayerText != value)
                {
                    _currentPlayerText = value;
                    OnPropertyChanged(nameof(CurrentPlayerText));
                }
            }
        }

        public Boolean SmallTableSize
        {
            get { return _smallTableSize; }
            set
            {
                if (_smallTableSize != value)
                {
                    _smallTableSize = value;
                    OnPropertyChanged(nameof(SmallTableSize));
                    if (value) CurrentSize = 6;
                }
            }
        }

        public Boolean MediumTableSize
        {
            get { return _mediumTableSize; }
            set
            {
                if (_mediumTableSize != value)
                {
                    _mediumTableSize = value;
                    OnPropertyChanged(nameof(MediumTableSize));
                    if (value) CurrentSize = 10;
                }
            }
        }

        public Boolean LargeTableSize
        {
            get { return _largeTableSize; }
            set
            {
                if (_largeTableSize != value)
                {
                    _largeTableSize = value;
                    OnPropertyChanged(nameof(LargeTableSize));
                    if (value) CurrentSize = 16;
                }
            }
        }

        public Int32 CurrentSize
        {
            get { return _currentSize; }
            set
            {
                if (_currentSize != value)
                {
                    _currentSize = value;
                    OnPropertyChanged(nameof(CurrentSize));
                }
            }
        }

        public Int32 OneTileSize
        {
            get { return _oneTileSize; }
            set
            {
                if (_oneTileSize != value)
                {
                    _oneTileSize = value;
                    OnPropertyChanged(nameof(OneTileSize));
                }
            }
        }

        public DelegateCommand LoadGameCommand { get; private set; }

        public DelegateCommand SaveGameCommand { get; private set; }

        public DelegateCommand NewGameWindowOpenCommand { get; private set; }

        public DelegateCommand NewGameWindowCloseCommand { get; private set; }

        public ObservableCollection<MineSweeperField> Fields { get; set; }

        #endregion

        #region Events

        public event EventHandler? LoadGame;
        public event EventHandler? SaveGame;
        public event EventHandler? NewGameWindowOpenExecuted;
        public event EventHandler? NewGameWindowCloseExecuted;

        #endregion

        #region Constructors

        public MineSweeperViewModel(IMineSweeperModel model)
        {
            _model = model;
            _model.GameStarted += new EventHandler(Model_GameStarted);
            _model.FieldChanged += new EventHandler<FieldChangedEventArgs>(Model_FieldChanged);
            _model.LoadSizeChanged += new EventHandler(Model_LoadSizeChanged);

            LoadGameCommand = new DelegateCommand(param => OnLoadGame());
            SaveGameCommand = new DelegateCommand(param => OnSaveGame());
            NewGameWindowOpenCommand = new DelegateCommand(param => OnNewGameWindowOpenExecuted());
            NewGameWindowCloseCommand = new DelegateCommand(param =>
            {
                if (Boolean.Parse(param?.ToString() ?? Boolean.FalseString))
                    NewGame_ChangeTableSize();
                OnNewGameWindowCloseExecuted();
            });

            Fields = new ObservableCollection<MineSweeperField>();
            CurrentPlayerText = "Az 1. játékos következik.";
            Refresh();
        }

        #endregion

        #region Private methods

        private void Refresh()
        {
            Fields.Clear();

            for (Int32 x = 0; x < _model.TableSize; x++)
            {
                for (Int32 y = 0; y < _model.TableSize; y++)
                {
                    Fields.Add(new MineSweeperField
                    {
                        Content = FieldToContent(_model[x, y].Item2),
                        IsCovered = _model[x, y].Item1,
                        X = x,
                        Y = y,
                        FieldChangeCommand = new DelegateCommand(param =>
                        {
                            if (param is MineSweeperField field)
                            {
                                try
                                {
                                    _model.StepGame(field.X, field.Y);
                                }
                                catch { }
                            }
                        })
                    });
                }
            }
        }

        private String FieldToContent(Int32 num)
        {
            switch (num)
            {
                case 0:
                    return "";
                case -1:
                    return "💣";
                default:
                    return num.ToString();
            }
        }

        private void NewGame_ChangeTableSize()
        {
            OneTileSize = 720 / CurrentSize;
            _model.ChangeSize(CurrentSize);
            CurrentPlayerText = "Az 1. játékos következik.";
        }

        #endregion

        #region Model event handlers

        private void Model_GameStarted(object? sender, EventArgs e)
        {
            CurrentPlayerText = "Az 1. játékos következik.";
            Refresh();
        }

        private void Model_FieldChanged(object? sender, FieldChangedEventArgs e)
        {
            CurrentPlayerText = (e.Player == Player.PlayerOne ? "A 2. játékos következik." : "Az 1. játékos következik.");
            Refresh();
        }

        private void Model_LoadSizeChanged(object? sender, EventArgs e)
        {
            CurrentSize = _model.TableSize;
            switch (CurrentSize)
            {
                case 6:
                    SmallTableSize = true;
                    MediumTableSize = false;
                    LargeTableSize = false;
                    break;
                case 10:
                    SmallTableSize = false;
                    MediumTableSize = true;
                    LargeTableSize = false;
                    break;
                case 16:
                    SmallTableSize = false;
                    MediumTableSize = false;
                    LargeTableSize = true;
                    break;
                default:
                    break;
            }
            OneTileSize = 720 / CurrentSize;
            Refresh();
        }

        #endregion

        #region Event methods

        private void OnLoadGame()
        {
            LoadGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnSaveGame()
        {
            SaveGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnNewGameWindowOpenExecuted()
        {
            NewGameWindowOpenExecuted?.Invoke(this, EventArgs.Empty);
        }

        private void OnNewGameWindowCloseExecuted()
        {
            NewGameWindowCloseExecuted?.Invoke(this, EventArgs.Empty);
        }

        #endregion
    }
}
