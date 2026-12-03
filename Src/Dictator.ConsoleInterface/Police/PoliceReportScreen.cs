using Dictator.ConsoleInterface.Common;
using Dictator.Core.Models;
using System;
using System.Linq;

namespace Dictator.ConsoleInterface.Police;

public interface IPoliceReportScreen
{
    public void Show(PoliceReport policeReport);
    public void ShowFinal(PoliceReport policeReport);
}

/// <summary>
///     Represents the screen that is displayed when the player is shown the police report.
/// </summary>
public class PoliceReportScreen : BaseScreen, IPoliceReportScreen
{
    private readonly IPressAnyKeyControl _pressAnyKeyControl;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PoliceReportScreen"/> class from a <see cref="IPressAnyKeyControl"/>
    ///     component.
    /// </summary>
    /// <param name="pressAnyKeyControl">The control that is displayed when the user is required to press a key.</param>
    public PoliceReportScreen(IConsoleService consoleService, IPressAnyKeyControl pressAnyKeyControl)
        : base(consoleService)
    {
        _pressAnyKeyControl = pressAnyKeyControl;
    }

    public void Show(PoliceReport policeReport)
    {
        RenderReport(policeReport, isFinal: false);
    }

    public void ShowFinal(PoliceReport policeReport)
    {
        RenderReport(policeReport, isFinal: true);
    }

    private void RenderReport(PoliceReport policeReport, bool isFinal)
    {
        _consoleService.SetBorderColor(ConsoleColor.Black);
        _consoleService.SetBackgroundColor(ConsoleColor.Black);
        _consoleService.SetForegroundColor(ConsoleColor.White);
        _consoleService.Clear();
        DisplayHeaders(policeReport.Month, isFinal);
        DisplayGroupStats(policeReport.Groups.ToArray());
        DisplayGovernmentStats(policeReport.PlayerStrength, policeReport.MonthlyRevolutionStrength);
        _pressAnyKeyControl.Show(ConsoleColor.DarkBlue);
    }

    private void DisplayHeaders(int month, bool isFinal)
    {
        _consoleService.WriteAt(1, 1, $"MONTH {month}                       ");
        if (isFinal)
        {
            _consoleService.SetFlash(true);
            _consoleService.WriteAt(15, 2, "FINAL", ConsoleColor.Black, ConsoleColor.White);
            _consoleService.SetFlash(false);
        }
        _consoleService.SetFlash(true);
        _consoleService.WriteAt(1, 4, "        ", ConsoleColor.Black, ConsoleColor.DarkBlue);
        _consoleService.SetFlash(false);
        _consoleService.WriteAt(9, 4, " POLICE  REPORT ", ConsoleColor.White, ConsoleColor.Black);
        _consoleService.SetFlash(true);
        _consoleService.WriteAt(25, 4, "        ", ConsoleColor.Black, ConsoleColor.DarkBlue);
        _consoleService.SetFlash(false);
        _consoleService.WriteAt(15, 6, "\u0099\u009A\u009B", ConsoleColor.Gray, ConsoleColor.Black);
        _consoleService.WriteAt(1, 7, " POPULARITY          STRENGTHS ");
        _consoleService.WriteAt(15, 7, "\u009C\u009D\u009E", ConsoleColor.Gray, ConsoleColor.Black);
    }

    private void DisplayGroupStats(Group[] groups)
    {
        for (int i = 0; i < groups.Length; i++)
        {
            int currentPopularity = groups[i].Popularity;
            int popularityStartIndex = 11 - currentPopularity;

            _consoleService.SetCursorPosition(popularityStartIndex, 9 + i);

            for (int p = currentPopularity; p > 0; p--)
            {
                _consoleService.Write(p.ToString(), ConsoleColor.DarkGreen, ConsoleColor.White);
            }

            _consoleService.Write((i + 1).ToString(), ConsoleColor.White, ConsoleColor.Black);

            bool isRevolution = groups[i].Status == GroupStatus.Revolution;
            if (isRevolution)
            {
                _consoleService.SetFlash(true);
            }
            _consoleService.WriteAt(12, 9 + i, $"{groups[i].DisplayName}", ConsoleColor.DarkYellow, ConsoleColor.Black);
            if (isRevolution)
            {
                _consoleService.SetFlash(false);
            }

            DisplayGroupStatus(groups[i]);

            for (int s = 1; s <= groups[i].Strength; s++)
            {
                _consoleService.Write(s.ToString(), ConsoleColor.DarkRed, ConsoleColor.White);
            }

            _consoleService.SetBackgroundColor(ConsoleColor.Black);
            _consoleService.SetForegroundColor(ConsoleColor.White);
        }
    }

    private void DisplayGroupStatus(Group group)
    {
        if (group.Status == GroupStatus.Assassination)
        {
            _consoleService.SetFlash(true);
            _consoleService.Write("A", ConsoleColor.White, ConsoleColor.Black);
            _consoleService.SetFlash(false);
        }
        else if (group.Status == GroupStatus.Revolution)
        {
            string allyNumber = group.Ally != null ? (((int)group.Ally.Type) + 1).ToString() : "R";
            _consoleService.Write(allyNumber, ConsoleColor.White, ConsoleColor.Black);
        }
        else
        {
            _consoleService.Write(" ", ConsoleColor.Black, ConsoleColor.Black);
        }
    }

    private void DisplayGovernmentStats(int playerStrength, int monthlyRevolutionStrength)
    {
        _consoleService.WriteAt(1, 18, $"  Your STRENGTH is {playerStrength}           ");
        _consoleService.WriteAt(1, 20, $"  STRENGTH for REVOLUTION is {monthlyRevolutionStrength} ");
    }
}
