using System.ComponentModel;
using Dictator.Core.Models;
using Dictator.Core.Services;

namespace Dictator.Core.Tests.Services;

[TestFixture]
public class StateManagementServiceTests
{
    private GameState _gameState = null!;
    private StateManagementService _stateManagementService = null!;

    [SetUp]
    public void SetUp()
    {
        _gameState = new GameState();
        _stateManagementService = new StateManagementService(_gameState);
    }

    [Test]
    public void HasLoanBeenGranted_InitiallyReturnsFalseForBothCountries()
    {
        Assert.That(_stateManagementService.HasLoanBeenGranted(LenderCountry.America), Is.False);
        Assert.That(_stateManagementService.HasLoanBeenGranted(LenderCountry.Russia), Is.False);
    }

    [Test]
    public void SetLoanHasBeenGranted_MarksSpecificCountryAsGranted()
    {
        _stateManagementService.SetLoanHasBeenGranted(LenderCountry.America);

        Assert.That(_stateManagementService.HasLoanBeenGranted(LenderCountry.America), Is.True);
        Assert.That(_stateManagementService.HasLoanBeenGranted(LenderCountry.Russia), Is.False);

        _stateManagementService.SetLoanHasBeenGranted(LenderCountry.Russia);

        Assert.That(_stateManagementService.HasLoanBeenGranted(LenderCountry.Russia), Is.True);
    }

    [Test]
    public void HasLoanBeenGranted_WithInvalidCountry_ThrowsInvalidEnumArgumentException()
    {
        Assert.Throws<InvalidEnumArgumentException>(() =>
            _stateManagementService.HasLoanBeenGranted((LenderCountry)99));
    }

    [Test]
    public void SetLoanHasBeenGranted_WithInvalidCountry_ThrowsInvalidEnumArgumentException()
    {
        Assert.Throws<InvalidEnumArgumentException>(() =>
            _stateManagementService.SetLoanHasBeenGranted((LenderCountry)99));
    }
}
