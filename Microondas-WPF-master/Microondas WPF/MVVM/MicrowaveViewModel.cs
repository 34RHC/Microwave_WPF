using Stateless;
using System.ComponentModel;
using System.Timers;
using System.Windows;
using System.Windows.Input;

namespace Microondas_WPF.MVVM
{
    public enum MicrowaveState
    {
        Off,
        On,
        DoorOpen,
        Cooking
    }

    // Clase para los triggers del microondas
    public enum MicrowaveTrigger
    {
        TurnOn,
        TurnOff,
        OpenDoor,
        CloseDoor,
        StartCooking,
        StopCooking
    }

    public class MicrowaveViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly MicrowaveModel _model;
        private readonly StateMachine<MicrowaveState, MicrowaveTrigger> _stateMachine;
        private System.Timers.Timer _cookingTimer;

        public ICommand OpenDoorCommand { get; }
        public ICommand CloseDoorCommand { get; }
        public ICommand StartCookingCommand { get; }
        public ICommand StopCookingCommand { get; }

        public MicrowaveViewModel(MicrowaveModel model)
        {
            _model = model;
            // Configurar la máquina de estado
            _stateMachine = new StateMachine<MicrowaveState, MicrowaveTrigger>(() => _model.State, s => _model.State = s);

            // Definir los estados
            _stateMachine.Configure(MicrowaveState.Off)
                .Permit(MicrowaveTrigger.TurnOn, MicrowaveState.On);

            _stateMachine.Configure(MicrowaveState.On)
                .Permit(MicrowaveTrigger.TurnOff, MicrowaveState.Off)
                .PermitIf(MicrowaveTrigger.OpenDoor, MicrowaveState.DoorOpen, () => !_model.IsDoorOpen)
                .PermitIf(MicrowaveTrigger.CloseDoor, MicrowaveState.On, () => _model.IsDoorOpen)
                .Permit(MicrowaveTrigger.StartCooking, MicrowaveState.Cooking);

            _stateMachine.Configure(MicrowaveState.Cooking)
                .Permit(MicrowaveTrigger.StopCooking, MicrowaveState.On)
                .OnEntry(() =>
                {
                    // Aquí puedes iniciar la cocción
                    // Por ejemplo, iniciar el temporizador
                    StartCookingTimer();
                })
                .OnExit(() =>
                {
                    // Aquí puedes detener la cocción
                    // Por ejemplo, detener el temporizador
                    StopCookingTimer();
                });

            // Inicializar el modelo
            _model.State = MicrowaveState.Off;
            _model.IsDoorOpen = false;
            _model.CookingTime = 0;
            _model.PowerLevel = 5;
        }
        // Métodos para controlar la máquina de estado
        public void TurnOn() => _stateMachine.Fire(MicrowaveTrigger.TurnOn);
        public void TurnOff() => _stateMachine.Fire(MicrowaveTrigger.TurnOff);
        public void OpenDoor()
        {
            // Lógica para abrir la puerta del microondas
            // Por ejemplo:
            if (State != MicrowaveState.Cooking)
            {
                State = MicrowaveState.DoorOpen;
            }
            _stateMachine.Fire(MicrowaveTrigger.OpenDoor);
        }
        public void CloseDoor()
        {
            // Lógica para cerrar la puerta del microondas
            // Por ejemplo:
            if (State == MicrowaveState.DoorOpen)
            {
                State = MicrowaveState.Off; // O cualquier otro estado que sea apropiado
            }
            _stateMachine.Fire(MicrowaveTrigger.CloseDoor);
        }
        public void StartCooking()
        {
            // Lógica para iniciar la cocción
            // Por ejemplo:
            if (State != MicrowaveState.Cooking && !IsDoorOpen)
            {
                State = MicrowaveState.Cooking;
                // Iniciar el temporizador, animaciones, etc.
            }
            _stateMachine.Fire(MicrowaveTrigger.StartCooking);
        }
        public void StopCooking()
        {
            // Lógica para detener la cocción
            // Por ejemplo:
            if (State == MicrowaveState.Cooking)
            {
                State = MicrowaveState.On; // O cualquier otro estado que sea apropiado
                                           // Detener el temporizador, animaciones, etc.
            }
            _stateMachine.Fire(MicrowaveTrigger.StopCooking);
        }





        // Métodos para iniciar y detener el temporizador de cocción
        private void StartCookingTimer()
        {
            // Crear un nuevo temporizador
            _cookingTimer = new System.Timers.Timer();

            // Establecer el intervalo del temporizador en milisegundos (aquí asumo que CookingTime está en segundos)
            _cookingTimer.Interval = _model.CookingTime * 1000;

            // Asignar el manejador de eventos para el evento Elapsed (cuando el temporizador expire)
            _cookingTimer.Elapsed += CookingTimerElapsed;

            // Iniciar el temporizador
            _cookingTimer.Start();
        }

        private void StopCookingTimer()
        {
            // Detener y liberar el temporizador
            _cookingTimer.Stop();
            _cookingTimer.Dispose();
        }

        // Manejador de eventos para el evento Elapsed del temporizador
        private void CookingTimerElapsed(object sender, ElapsedEventArgs e)
        {
            // Aquí puedes realizar las acciones necesarias cuando el tiempo de cocción haya transcurrido
            // Por ejemplo, detener el temporizador, cambiar el estado del microondas, etc.
            StopCookingTimer();
            // Ejemplo de cómo cambiar el estado del microondas después de que termine el tiempo de cocción
            Application.Current.Dispatcher.Invoke(() => { StopCooking(); });
        }

        public bool IsDoorOpen
        {
            get => _model.IsDoorOpen;
            set
            {
                _model.IsDoorOpen = value;
                OnPropertyChanged(nameof(IsDoorOpen));
            }
        }

        public MicrowaveState State
        {
            get => _model.State;
            set
            {
                _model.State = value;
                OnPropertyChanged(nameof(State));
            }
        }

        public int CookingTime
        {
            get => _model.CookingTime;
            set
            {
                _model.CookingTime = value;
                OnPropertyChanged(nameof(CookingTime));
            }
        }

        public int PowerLevel
        {
            get => _model.PowerLevel;
            set
            {
                _model.PowerLevel = value;
                OnPropertyChanged(nameof(PowerLevel));
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
