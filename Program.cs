using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

class HostelApp
{
    private static User currentUser;
    private const string USERS_FILE = "users.txt";
    private const string COMPLAINTS_FILE = "complaints.txt";
    private const string DELIMITER = "|";
    private static Encoding UTF8 = Encoding.UTF8;

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Header();
            int choice = ShowMainMenu();

            switch (choice)
            {
                case 1:
                    SignUp();
                    break;
                case 2:
                    Login();
                    break;
                case 3:
                    ChangePassword();
                    break;
                case 4:
                    AdminLogin();
                    break;
                case 5:
                    Console.Clear();
                    Header();
                    Console.WriteLine("\n\n| Thank you for using our system. Goodbye!");
                    System.Threading.Thread.Sleep(1500);
                    Console.Clear();
                    return;
                default:
                    Console.Clear();
                    Header();
                    Console.WriteLine("\n\n| You've selected a wrong option. Please try again!");
                    WaitForKey();
                    break;
            }
        }
    }

    static void Header()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("============================================================");
        Console.WriteLine("=          __     __  ___  ___                        __   =");
        Console.WriteLine("=  |  |  //  \\\\  |__   |  |    |     |    |\\\\    //| |__   =");
        Console.WriteLine("=  |--| |      |    |  |  |--  |   - |    | \\\\  // |    |  =");
        Console.WriteLine("=  |  |  \\\\__//  |__|  |  |___ |___  |___ |  \\\\//  | |__|  =");
        Console.WriteLine("=                                                          =");
        Console.WriteLine("============================================================");
        Console.ResetColor();
    }

    static int ShowMainMenu()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n|-------------------| WELCOME TO LMS ! |-------------------|");
        Console.ResetColor();
        Console.WriteLine("\n\n| 1. Sign up");
        Console.WriteLine("\n\n| 2. Login");
        Console.WriteLine("\n\n| 3. Change Password");
        Console.WriteLine("\n\n| 4. Admin Login");
        Console.WriteLine("\n\n| 5. Exit");
        Console.WriteLine("\n\n| Select your option: \n");

        return GetIntInput();
    }

    static void WaitForKey()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("\nPress any key to continue...");
        Console.ResetColor();
        Console.ReadKey(true);
    }

    static int GetIntInput()
    {
        if (int.TryParse(Console.ReadLine(), out int result))
            return result;
        return -1;
    }

    static string GetNonEmptyInput(string prompt)
    {
        string input;
        do
        {
            Console.WriteLine(prompt);
            input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("| Input cannot be empty. Please try again.\n");
                Console.ResetColor();
            }
        } while (string.IsNullOrEmpty(input));
        return input;
    }

    static void SignUp()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n|-------------------| LET'S GET YOU SIGNED UP ! |-------------------|");
        Console.ResetColor();

        string first_name = GetNonEmptyInput("\n\n| Enter your first name: \n\n");
        string last_name = GetNonEmptyInput("\n\n| Enter your last name: \n\n");

        string gender = GetGenderInput();
        string title = (gender == "M" || gender == "m") ? "MR." : "MS.";

        string hall_name = GetNonEmptyInput("\n\n| Please enter your hostel name: \n\n");
        string room_number = GetNonEmptyInput("\n\n| Please enter your room number: \n\n");
        string registration_number = GetNonEmptyInput("\n\n| Please enter your registration number: \n\n");

        // Check if registration number already exists
        if (UserExists(registration_number))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\n| This registration number is already registered!");
            Console.ResetColor();
            WaitForKey();
            return;
        }

        string password = GetNonEmptyInput("\n\n| Please decide your password: \n\n");

        User newUser = new User
        {
            RegistrationNumber = registration_number,
            Password = password,
            FirstName = first_name,
            LastName = last_name,
            Gender = gender,
            Title = title,
            HallName = hall_name,
            RoomNumber = room_number,
            TotalBill = 0
        };

        try
        {
            SaveUser(newUser);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n| All Done! Congratulations! Now you can log-in to your account.");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n\n| Error during signup: {ex.Message}");
            Console.ResetColor();
        }

        WaitForKey();
        System.Threading.Thread.Sleep(1000);
    }

    static string GetGenderInput()
    {
        while (true)
        {
            Console.WriteLine("\n\n| Enter your gender (M/F):\n\n");
            string gender = Console.ReadLine()?.Trim();

            if ((gender == "M" || gender == "m" || gender == "F" || gender == "f") && !string.IsNullOrEmpty(gender))
                return gender;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\n| Invalid gender! Enter M or F:\n");
            Console.ResetColor();
        }
    }

    static bool UserExists(string regNumber)
    {
        try
        {
            if (!File.Exists(USERS_FILE)) return false;

            using (StreamReader reader = new StreamReader(USERS_FILE, UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    User user = ParseUser(line);
                    if (user?.RegistrationNumber == regNumber)
                        return true;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking user: {ex.Message}");
        }
        return false;
    }

    static void Login()
    {
        Console.Clear();
        Header();

        for (int counter = 3; counter > 0; counter--)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\n|-------------------| LET'S LOG BACK IN ! |-------------------|");
            Console.ResetColor();

            string registration_checker = GetNonEmptyInput("\n\n| Enter your registration number: \n\n");
            string password_checker = GetNonEmptyInput("\n\n| Enter your password: \n\n");

            User user = FindUser(registration_checker, password_checker);

            if (user != null)
            {
                currentUser = user;
                Console.WriteLine($"\n\nWELCOME BACK {user.Title} {user.FirstName}!");
                WaitForKey();
                HomePage();
                return;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\nWrong registration number or password!");
                Console.ResetColor();
            }

            Console.WriteLine($"\n\nAttempts left: {counter - 1}\n");
            WaitForKey();
            Console.Clear();
            Header();
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n\nToo many failed attempts. Returning to main menu.");
        Console.ResetColor();
        WaitForKey();
    }

    static User FindUser(string regNumber, string password)
    {
        try
        {
            if (!File.Exists(USERS_FILE)) return null;

            using (StreamReader reader = new StreamReader(USERS_FILE, UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    User user = ParseUser(line);
                    if (user != null && user.RegistrationNumber == regNumber && user.Password == password)
                        return user;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error finding user: {ex.Message}");
        }
        return null;
    }

    static void ChangePassword()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n-------------------| CHANGING YOUR PASSWORD! |-------------------\n");
        Console.ResetColor();

        Console.WriteLine("In order to reset your password, you must prove your identity.");
        Console.WriteLine("Type Exit if you wish to return, otherwise enter your registration number.\n");

        string input = Console.ReadLine()?.Trim();

        if (input?.ToLower() == "exit")
            return;

        User user = FindUserByRegistration(input);
        if (user == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\nUser not found!");
            Console.ResetColor();
            WaitForKey();
            return;
        }

        // Security questions
        if (!VerifyIdentity(user))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\nIdentity verification failed!");
            Console.ResetColor();
            WaitForKey();
            return;
        }

        // Get new password
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n-------------------| CHANGING YOUR PASSWORD! |-------------------\n");
        Console.ResetColor();

        string newPassword = GetNonEmptyInput("Type your new password: \n");
        string confirmPassword = GetNonEmptyInput("\n\nRe-Enter your new password to confirm it: \n");

        if (newPassword != confirmPassword)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\nPasswords do not match!");
            Console.ResetColor();
            WaitForKey();
            return;
        }

        user.Password = newPassword;
        UpdateUser(user);

        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n-------------------| CHANGING YOUR PASSWORD! |-------------------\n");
        Console.ResetColor();
        Console.WriteLine("\n\nYou have successfully changed your password. You can now login to your account!\n");
        WaitForKey();
    }

    static User FindUserByRegistration(string regNumber)
    {
        try
        {
            if (!File.Exists(USERS_FILE)) return null;

            using (StreamReader reader = new StreamReader(USERS_FILE, UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    User user = ParseUser(line);
                    if (user?.RegistrationNumber == regNumber)
                        return user;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        return null;
    }

    static bool VerifyIdentity(User user)
    {
        while (true)
        {
            Console.Clear();
            Header();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\n-------------------| IDENTITY VERIFICATION |-------------------\n");
            Console.ResetColor();

            string answer = GetNonEmptyInput($"What is your first name? (Enter {user.FirstName}): \n");
            if (answer != user.FirstName)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Wrong answer!");
                Console.ResetColor();
                WaitForKey();
                continue;
            }

            answer = GetNonEmptyInput($"\nWhat is your hostel name? (Enter {user.HallName}): \n");
            if (answer != user.HallName)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Wrong answer!");
                Console.ResetColor();
                WaitForKey();
                continue;
            }

            answer = GetNonEmptyInput($"\nWhat is your room number? (Enter {user.RoomNumber}): \n");
            if (answer != user.RoomNumber)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Wrong answer!");
                Console.ResetColor();
                WaitForKey();
                continue;
            }

            return true;
        }
    }

    static void HomePage()
    {
        while (true)
        {
            Console.Clear();
            Header();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\n|-------------------| WELCOME TO THE HOMEPAGE! |-------------------|");
            Console.ResetColor();
            Console.WriteLine("\n\n| 1. Check Menu");
            Console.WriteLine("\n\n| 2. Confirm your Haazri");
            Console.WriteLine("\n\n| 3. Calculate your Mess Total");
            Console.WriteLine("\n\n| 4. Submit your Complaints");
            Console.WriteLine("\n\n| 5. Logout");
            Console.WriteLine("\n\n| Select your option: \n");

            int choice = GetIntInput();
            System.Threading.Thread.Sleep(200);

            switch (choice)
            {
                case 1:
                    Menu();
                    break;
                case 2:
                    Haazri();
                    break;
                case 3:
                    MessTotal();
                    break;
                case 4:
                    Complaints();
                    break;
                case 5:
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid option! Please try again.");
                    Console.ResetColor();
                    WaitForKey();
                    break;
            }
        }
    }

    static void Menu()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n---------------------| MENU SECTION |---------------------\n");
        Console.ResetColor();

        Console.WriteLine("___________________________________________________________________");
        Console.WriteLine("|    Day     |           Lunch         |           Dinner         |");
        Console.WriteLine("|------------|-------------------------|--------------------------|");
        Console.WriteLine("|  Monday    | Achar Chicken   (Rs130) | Daal Chawal      (Rs110) |");
        Console.WriteLine("|  Tuesday   | Chicken Roast   (Rs160) | Chicken Jalfraze (Rs130) |");
        Console.WriteLine("|  Wednesday | Chicken Biryani (Rs150) | Chicken Haleem   (Rs 90) |");
        Console.WriteLine("|  Thursday  | Channay         (Rs100) | Surprise         (Rs180) |");
        Console.WriteLine("|  Friday    | Chinese Rice    (Rs150) | Vegetables       (Rs100) |");
        Console.WriteLine("|  Saturday  | Chicken Aloo    (Rs150) | Curry Pakora     (Rs110) |");
        Console.WriteLine("|__Sunday____|_Aloo_Paratha____(Rs120)_|_Channay_Anda_____(Rs130)_|");

        WaitForKey();
        HomePage();
    }

    static void Haazri()
    {
        while (true)
        {
            Console.Clear();
            Header();
            Console.WriteLine("\n\n-------------------| HAAZRI SECTION |-------------------\n");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Enter 1 to continue");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nEnter 0 to exit");
            Console.ResetColor();

            Console.WriteLine("\nChoice: \n");
            int choice = GetIntInput();

            if (choice == 0)
                return;

            if (choice != 1)
            {
                Console.WriteLine("\n\nInvalid option! Please enter 1 or 0.\n");
                WaitForKey();
                continue;
            }

            string day = GetNonEmptyInput("\n\nEnter the day (e.g., Monday): \n");
            if (!IsValidDay(day))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\nInvalid day!");
                Console.ResetColor();
                WaitForKey();
                continue;
            }

            string time = GetNonEmptyInput("\n\nEnter the time (Lunch/Dinner): \n");
            if (!IsValidTime(time))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\nInvalid time!");
                Console.ResetColor();
                WaitForKey();
                continue;
            }

            Console.WriteLine("\n\nEnter quantity: \n");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid quantity!");
                Console.ResetColor();
                WaitForKey();
                continue;
            }

            float bill = CalculateBill(day, time, quantity);
            currentUser.TotalBill += bill;

            try
            {
                UpdateUser(currentUser);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n\nHaazri recorded! Bill: Rs{bill}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
            }

            WaitForKey();
        }
    }

    static bool IsValidDay(string day)
    {
        string[] validDays = { "Monday", "monday", "Tuesday", "tuesday", "Wednesday", "wednesday",
                              "Thursday", "thursday", "Friday", "friday", "Saturday", "saturday",
                              "Sunday", "sunday" };
        return validDays.Contains(day);
    }

    static bool IsValidTime(string time)
    {
        string[] validTimes = { "Lunch", "lunch", "Dinner", "dinner" };
        return validTimes.Contains(time);
    }

    static float CalculateBill(string day, string time, int quantity)
    {
        float bill = 0;
        day = day.ToLower();
        time = time.ToLower();

        if (day == "monday" && time == "lunch") bill = 130 * quantity;
        else if (day == "monday" && time == "dinner") bill = 110 * quantity;
        else if (day == "tuesday" && time == "lunch") bill = 160 * quantity;
        else if (day == "tuesday" && time == "dinner") bill = 130 * quantity;
        else if (day == "wednesday" && time == "lunch") bill = 150 * quantity;
        else if (day == "wednesday" && time == "dinner") bill = 90 * quantity;
        else if (day == "thursday" && time == "lunch") bill = 100 * quantity;
        else if (day == "thursday" && time == "dinner") bill = 180 * quantity;
        else if (day == "friday" && time == "lunch") bill = 150 * quantity;
        else if (day == "friday" && time == "dinner") bill = 100 * quantity;
        else if (day == "saturday" && time == "lunch") bill = 150 * quantity;
        else if (day == "saturday" && time == "dinner") bill = 110 * quantity;
        else if (day == "sunday" && time == "lunch") bill = 120 * quantity;
        else if (day == "sunday" && time == "dinner") bill = 130 * quantity;

        return bill;
    }

    static void MessTotal()
    {
        Console.Clear();
        Header();
        Console.WriteLine("\n\n -------------------| BILL SECTION |-------------------\n");
        Console.WriteLine($"The total monthly bill for {currentUser.Title} {currentUser.FirstName} is Rs{currentUser.TotalBill}.\n");
        WaitForKey();
    }

    static void Complaints()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n-------------------| COMPLAINTS SECTION |-------------------\n");
        Console.ResetColor();

        Console.WriteLine("1. View Your Complaints");
        Console.WriteLine("2. Submit a New Complaint");
        Console.WriteLine("3. Back to Menu\n");

        int choice = GetIntInput();

        switch (choice)
        {
            case 1:
                ViewComplaints();
                break;
            case 2:
                SubmitComplaint();
                break;
            case 3:
                return;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid option!");
                Console.ResetColor();
                WaitForKey();
                break;
        }
    }

    static void ViewComplaints()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n-------------------| YOUR COMPLAINTS |-------------------\n");
        Console.ResetColor();

        try
        {
            if (!File.Exists(COMPLAINTS_FILE))
            {
                Console.WriteLine("No complaints yet.");
                WaitForKey();
                return;
            }

            bool found = false;
            using (StreamReader reader = new StreamReader(COMPLAINTS_FILE, UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Complaint complaint = ParseComplaint(line);
                    if (complaint?.RegNumber == currentUser.RegistrationNumber)
                    {
                        Console.WriteLine($"[{complaint.Date}] {complaint.Message}");
                        found = true;
                    }
                }
            }

            if (!found)
                Console.WriteLine("No complaints yet.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        WaitForKey();
    }

    static void SubmitComplaint()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n-------------------| SUBMIT COMPLAINT |-------------------\n");
        Console.ResetColor();

        string complaintText = GetNonEmptyInput("Enter your complaint: \n");

        try
        {
            Complaint complaint = new Complaint
            {
                RegNumber = currentUser.RegistrationNumber,
                StudentName = currentUser.FirstName,
                Message = complaintText,
                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            using (StreamWriter writer = new StreamWriter(COMPLAINTS_FILE, true, UTF8))
            {
                writer.WriteLine(complaint.ToString());
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\nComplaint submitted successfully!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }

        WaitForKey();
    }

    static void AdminLogin()
    {
        Console.Clear();
        Header();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\nAdmin Username: ");
        Console.ResetColor();
        string adminUser = Console.ReadLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\nAdmin Password: ");
        Console.ResetColor();
        string adminPass = Console.ReadLine();

        if (adminUser == "admin" && adminPass == "admin@123")
        {
            AdminPanel();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\nInvalid admin credentials!");
            Console.ResetColor();
            WaitForKey();
        }
    }

    static void AdminPanel()
    {
        while (true)
        {
            Console.Clear();
            Header();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\n|-------------------| ADMIN PANEL |-------------------|");
            Console.ResetColor();
            Console.WriteLine("\n\n| 1. View All Users");
            Console.WriteLine("\n\n| 2. Reset Student Password");
            Console.WriteLine("\n\n| 3. Clear Student Mess Bill");
            Console.WriteLine("\n\n| 4. View All Complaints");
            Console.WriteLine("\n\n| 5. Exit Admin Panel");
            Console.WriteLine("\n\n| Select option: \n");

            int choice = GetIntInput();

            switch (choice)
            {
                case 1:
                    ViewAllUsers();
                    break;
                case 2:
                    ResetStudentPassword();
                    break;
                case 3:
                    ClearStudentBill();
                    break;
                case 4:
                    ViewAllComplaints();
                    break;
                case 5:
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n\nInvalid option!");
                    Console.ResetColor();
                    WaitForKey();
                    break;
            }
        }
    }

    static void ViewAllUsers()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n|-------------------| USERS PANEL |-------------------|");
        Console.ResetColor();

        if (!File.Exists(USERS_FILE))
        {
            Console.WriteLine("No users found!");
            WaitForKey();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n\nREG NO\t\tNAME\t\tHALL\t\tROOM\t\tTOTAL");
        Console.ResetColor();
        Console.WriteLine("---------------------------------------------------------------------------------------------------");

        try
        {
            using (StreamReader reader = new StreamReader(USERS_FILE, UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    User user = ParseUser(line);
                    if (user != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{user.RegistrationNumber}\t\t{user.FirstName}\t\t{user.HallName}\t\t{user.RoomNumber}\t\tRs{user.TotalBill}");
                        Console.ResetColor();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        WaitForKey();
    }

    static void ResetStudentPassword()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n|-------------------| PASSWORD PANEL |-------------------|");
        Console.ResetColor();

        string regNumber = GetNonEmptyInput("\n\nEnter registration number: \n");
        User user = FindUserByRegistration(regNumber);

        if (user == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\nStudent not found!");
            Console.ResetColor();
            WaitForKey();
            return;
        }

        string newPassword = GetNonEmptyInput("\n\nEnter new password: \n");
        user.Password = newPassword;

        try
        {
            UpdateUser(user);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\nPassword reset successful!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }

        WaitForKey();
    }

    static void ClearStudentBill()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n|-------------------| BILL PANEL |-------------------|");
        Console.ResetColor();

        string regNumber = GetNonEmptyInput("\n\nEnter registration number: \n");
        User user = FindUserByRegistration(regNumber);

        if (user == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\nStudent not found!");
            Console.ResetColor();
            WaitForKey();
            return;
        }

        user.TotalBill = 0;

        try
        {
            UpdateUser(user);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\nBill cleared successfully!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }

        WaitForKey();
    }

    static void ViewAllComplaints()
    {
        Console.Clear();
        Header();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n\n|-------------------| ALL COMPLAINTS |-------------------|");
        Console.ResetColor();

        if (!File.Exists(COMPLAINTS_FILE))
        {
            Console.WriteLine("\nNo complaints yet.");
            WaitForKey();
            return;
        }

        try
        {
            using (StreamReader reader = new StreamReader(COMPLAINTS_FILE, UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Complaint complaint = ParseComplaint(line);
                    if (complaint != null)
                    {
                        Console.WriteLine($"\nStudent: {complaint.StudentName} (Reg: {complaint.RegNumber})");
                        Console.WriteLine($"Date: {complaint.Date}");
                        Console.WriteLine($"Complaint: {complaint.Message}");
                        Console.WriteLine("---");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        WaitForKey();
    }

    // ===== FILE OPERATIONS =====

    static void SaveUser(User user)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(USERS_FILE, true, UTF8))
            {
                writer.WriteLine(user.ToString());
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error saving user: {ex.Message}");
        }
    }

    static void UpdateUser(User updatedUser)
    {
        try
        {
            List<string> lines = new List<string>();
            if (File.Exists(USERS_FILE))
            {
                using (StreamReader reader = new StreamReader(USERS_FILE, UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        User user = ParseUser(line);
                        if (user?.RegistrationNumber == updatedUser.RegistrationNumber)
                        {
                            lines.Add(updatedUser.ToString());
                        }
                        else
                        {
                            lines.Add(line);
                        }
                    }
                }
            }

            using (StreamWriter writer = new StreamWriter(USERS_FILE, false, UTF8))
            {
                foreach (string line in lines)
                {
                    writer.WriteLine(line);
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error updating user: {ex.Message}");
        }
    }

    static User ParseUser(string line)
    {
        try
        {
            if (string.IsNullOrEmpty(line)) return null;

            string[] parts = line.Split(new[] { DELIMITER }, StringSplitOptions.None);
            if (parts.Length < 9) return null;

            return new User
            {
                RegistrationNumber = parts[0],
                Password = parts[1],
                FirstName = parts[2],
                LastName = parts[3],
                Gender = parts[4],
                Title = parts[5],
                HallName = parts[6],
                RoomNumber = parts[7],
                TotalBill = float.TryParse(parts[8], out float bill) ? bill : 0
            };
        }
        catch
        {
            return null;
        }
    }

    static Complaint ParseComplaint(string line)
    {
        try
        {
            if (string.IsNullOrEmpty(line)) return null;

            string[] parts = line.Split(new[] { DELIMITER }, StringSplitOptions.None);
            if (parts.Length < 4) return null;

            return new Complaint
            {
                RegNumber = parts[0],
                StudentName = parts[1],
                Date = parts[2],
                Message = parts[3]
            };
        }
        catch
        {
            return null;
        }
    }
}

// ===== USER CLASS =====
class User
{
    public string RegistrationNumber { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Gender { get; set; }
    public string Title { get; set; }
    public string HallName { get; set; }
    public string RoomNumber { get; set; }
    public float TotalBill { get; set; }

    public override string ToString()
    {
        return $"{RegistrationNumber}|{Password}|{FirstName}|{LastName}|{Gender}|{Title}|{HallName}|{RoomNumber}|{TotalBill}";
    }
}

// ===== COMPLAINT CLASS =====
class Complaint
{
    public string RegNumber { get; set; }
    public string StudentName { get; set; }
    public string Date { get; set; }
    public string Message { get; set; }

    public override string ToString()
    {
        return $"{RegNumber}|{StudentName}|{Date}|{Message}";
    }
}
