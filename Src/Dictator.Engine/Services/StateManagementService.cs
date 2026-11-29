using Dictator.Core.Models;
using System.ComponentModel;

namespace Dictator.Core.Services;

public interface IStateManagementService
{
    void Initialise();
    bool HasLoanBeenGranted(LenderCountry lenderCountry);
    void SetLoanHasBeenGranted(LenderCountry lenderCountry);
}

public class StateManagementService : IStateManagementService
{
    private readonly IGameState _gameState;

    public StateManagementService(IGameState gameState)
    {
        _gameState = gameState;
    }

    public void Initialise()
    {
        _gameState.HasAmericanLoanBeenGranted = false;
        _gameState.HasRussianLoanBeenGranted = false;
    }

    public bool HasLoanBeenGranted(LenderCountry lenderCountry)
    {
        if (lenderCountry == LenderCountry.America)
        {
            return _gameState.HasAmericanLoanBeenGranted;
        }
        else if (lenderCountry == LenderCountry.Russia)
        {
            return _gameState.HasRussianLoanBeenGranted;
        }

        throw new InvalidEnumArgumentException(nameof(lenderCountry));
    }

    public void SetLoanHasBeenGranted(LenderCountry lenderCountry)
    {
        if (lenderCountry == LenderCountry.America)
        {
            _gameState.HasAmericanLoanBeenGranted = true;
            return;
        }
        else if (lenderCountry == LenderCountry.Russia)
        {
            _gameState.HasRussianLoanBeenGranted = true;
            return;
        }

        throw new InvalidEnumArgumentException(nameof(lenderCountry));
    }
}
