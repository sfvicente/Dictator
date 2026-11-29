using System.Collections.Generic;
using Dictator.ConsoleInterface;
using Dictator.ConsoleInterface.Common;
using Dictator.ConsoleInterface.PresidentialDecision;
using Dictator.ConsoleInterface.Revolution;
using Dictator.Core.Models;

namespace Dictator.ConsoleInterfaces.Tests.Revolution;

[TestFixture]
public class RevolutionAndLoanDialogsTests
{
    private Mock<IConsoleService> _consoleServiceMock;
    private Mock<IPressAnyKeyControl> _pressAnyKeyControlMock;

    [SetUp]
    public void SetUp()
    {
        _consoleServiceMock = new Mock<IConsoleService>();
        _pressAnyKeyControlMock = new Mock<IPressAnyKeyControl>();
    }

    [Test]
    public void LoanApplicationScreen_Show_ClearsAndDisplaysApplicationAndFlashingWait()
    {
        var screen = new LoanApplicationScreen(_consoleServiceMock.Object, _pressAnyKeyControlMock.Object);

        screen.Show();

        _consoleServiceMock.Verify(cs => cs.SetBorderColor(ConsoleColor.DarkRed), Times.Once);
        _consoleServiceMock.Verify(cs => cs.Clear(ConsoleColor.DarkYellow, ConsoleColor.Black), Times.Once);
        _consoleServiceMock.Verify(cs => cs.WriteAt(1, 3, "  APPLICATION for FOREIGN AID   ", ConsoleColor.DarkRed, ConsoleColor.White), Times.Once);
        _consoleServiceMock.Verify(cs => cs.WriteAt(14, 13, "WAIT", ConsoleColor.DarkYellow, ConsoleColor.Black), Times.Once);
        _pressAnyKeyControlMock.Verify(p => p.Show(), Times.Once);
    }

    [Test]
    public void RevolutionAskForHelpDialog_Show_DisplaysPossibleAlliesAndIgnoresInvalidKeysUntilValidSelection()
    {
        var dialog = new RevolutionAskForHelpDialog(_consoleServiceMock.Object);
        var revolutionary = new Revolutionary
        {
            RevolutionaryGroupName = "The ARMY",
            RevolutionaryGroupAllyName = "The GUERILLAS",
            CombinedStrength = 12
        };
        var possibleAllies = new Dictionary<int, Group>
        {
            { 2, new Group(GroupType.Peasants, 7, 6, "The PEASANTS", " PEASANTS ") },
            { 6, new Group(GroupType.SecretPolice, 8, 6, "The SECRET POLICE", " S.POLICE ") }
        };

        // Press D1 (not in possibleAllies), then D6 (valid)
        _consoleServiceMock
            .SetupSequence(cs => cs.ReadKey())
            .Returns(ConsoleKey.D1)
            .Returns(ConsoleKey.D6);

        int selectedGroupId = dialog.Show(revolutionary, possibleAllies);

        Assert.That(selectedGroupId, Is.EqualTo(6));
        _consoleServiceMock.Verify(cs => cs.Clear(ConsoleColor.Gray, ConsoleColor.Black), Times.Once);
        _consoleServiceMock.Verify(cs => cs.WriteCenteredAt(5, "The ARMY have joined with"), Times.Once);
        _consoleServiceMock.Verify(cs => cs.WriteCenteredAt(6, "The GUERILLAS"), Times.Once);
        _consoleServiceMock.Verify(cs => cs.WriteAt(1, 7, "  Their combined STRENGTH is 12 "), Times.Once);
        _consoleServiceMock.Verify(cs => cs.WriteAt(6, 16, "2 The PEASANTS"), Times.Once);
        _consoleServiceMock.Verify(cs => cs.WriteAt(6, 20, "6 The SECRET POLICE"), Times.Once);
    }
}
