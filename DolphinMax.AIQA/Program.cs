using System;
using System.Collections.Generic;
using System.Diagnostics;
using DolphinMax.AIQA.Models;
using DolphinMax.AIQA.Services;

namespace DolphinMax.AIQA
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DolphinMax AIQA";

            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine("==================================");
            Console.WriteLine("   DolphinMax AIQA Started");
            Console.WriteLine("==================================");
            Console.WriteLine();

            SeleniumService selenium = new SeleniumService();
            List<TestResult> results = new List<TestResult>();

            // ==========================================
            // MENU
            // ==========================================
            Console.WriteLine("Select Test Suite");
            Console.WriteLine("1 - AI Login Suite");
            Console.WriteLine("2 - Navigation Smoke Suite");
            Console.WriteLine("3 - Full Suite");
            Console.WriteLine("4 - Leave Module Smoke Suite");
            Console.WriteLine();
            Console.Write("Enter Choice: ");

            string choice = Console.ReadLine();

            Console.WriteLine();

            // ==========================================
            // OPTION 1 = LOGIN ONLY
            // ==========================================
            if (choice == "1")
            {
                RunLoginSuite(results, selenium);
            }

            // ==========================================
            // OPTION 2 = NAVIGATION ONLY
            // ==========================================
            else if (choice == "2")
            {
                RunNavigationSuite(results, selenium);
            }

            // ==========================================
            // OPTION 3 = FULL SUITE
            // ==========================================
            else if (choice == "3")
            {
                RunLoginSuite(results, selenium);
                RunNavigationSuite(results, selenium);
                RunLeaveSuite(results, selenium);
            }

            // ==========================================
            // OPTION 4 = LEAVE ONLY
            // ==========================================
            else if (choice == "4")
            {
                RunLeaveSuite(results, selenium);
            }

            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid selection.");
                Console.ResetColor();
            }

            // ==========================================
            // SUMMARY
            // ==========================================
            sw.Stop();

            int pass = results.FindAll(x => x.Status == "PASS").Count;
            int fail = results.FindAll(x => x.Status == "FAIL").Count;
            int error = results.FindAll(x => x.Status == "ERROR").Count;

            Console.WriteLine();
            Console.WriteLine("==================================");
            Console.WriteLine("SUMMARY");
            Console.WriteLine("==================================");
            Console.WriteLine("Total : " + results.Count);
            Console.WriteLine("Pass  : " + pass);
            Console.WriteLine("Fail  : " + fail);
            Console.WriteLine("Error : " + error);
            Console.WriteLine("Time  : " + sw.Elapsed.TotalSeconds + " sec");

            Console.ReadLine();
        }

        // ==========================================
        // LOGIN SUITE
        // ==========================================
        static void RunLoginSuite(
            List<TestResult> results,
            SeleniumService selenium)
        {
            Console.WriteLine("Generating AI Login Test Cases...");

            OllamaService ai = new OllamaService();

            List<LoginTestCase> tests =
                ai.GenerateLoginTestCases();

            Console.WriteLine("Total AI Test Cases: " + tests.Count);
            Console.WriteLine();

            foreach (var test in tests)
            {
                TestResult result =
                    selenium.RunLoginTest(test);

                results.Add(result);

                PrintResult(result);
            }
        }

        // ==========================================
        // NAVIGATION SUITE
        // ==========================================
        static void RunNavigationSuite(
            List<TestResult> results,
            SeleniumService selenium)
        {
            Console.WriteLine("Running Navigation Smoke Suite...");
            Console.WriteLine();

            bool loggedIn = selenium.IsLoggedIn();

            if (!loggedIn)
            {
                loggedIn = selenium.LoginOrangeHRM("Admin", "admin123");
            }

            if (!loggedIn)
            {
                TestResult fail = new TestResult();
                fail.Description = "Login For Navigation";
                fail.Status = "FAIL";
                fail.Message = "Could not login.";

                results.Add(fail);
                PrintResult(fail);
                return;
            }

            string[] menus =
            {
                "Admin",
                "PIM",
                "Leave",
                "Time",
                "My Info"
            };

            foreach (string menu in menus)
            {
                TestResult result =
                    selenium.RunMenuSmokeTest(menu);

                results.Add(result);

                PrintResult(result);
            }
        }

        // ==========================================
        // LEAVE SUITE
        // ==========================================
        static void RunLeaveSuite(
            List<TestResult> results,
            SeleniumService selenium)
        {
            Console.WriteLine("Running Leave Module Smoke Suite...");
            Console.WriteLine();

            bool loggedIn = selenium.IsLoggedIn();

            if (!loggedIn)
            {
                loggedIn = selenium.LoginOrangeHRM("Admin", "admin123");
            }

            if (!loggedIn)
            {
                TestResult fail = new TestResult();
                fail.Description = "Login For Leave Suite";
                fail.Status = "FAIL";
                fail.Message = "Could not login.";

                results.Add(fail);
                PrintResult(fail);
                return;
            }

            List<TestResult> leaveResults = new List<TestResult>();

            leaveResults.Add(
                selenium.RunLeavePageSmokeTest());

            leaveResults.Add(
                selenium.RunApplyLeaveSmokeTest());

            foreach (var item in leaveResults)
            {
                results.Add(item);
                PrintResult(item);
            }
        }

        // ==========================================
        // PRINT RESULT
        // ==========================================
        static void PrintResult(TestResult result)
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Running: " + result.Description);

            if (result.Status == "PASS")
                Console.ForegroundColor = ConsoleColor.Green;
            else if (result.Status == "FAIL")
                Console.ForegroundColor = ConsoleColor.Red;
            else
                Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine(
                result.Status + " - " + result.Description);

            Console.ResetColor();

            Console.WriteLine(result.Message);
            Console.WriteLine();
        }
    }
}