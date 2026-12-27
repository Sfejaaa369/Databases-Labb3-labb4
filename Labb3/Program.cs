using Labb3.Data;
using Labb3.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Client.NativeInterop;
using System.Data.Common;
using System.Diagnostics;
using System.Linq.Expressions;

namespace Labb3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool showMenu = true;
            while (showMenu)
            {
                Console.WriteLine("What do you wish to do?\n" +
                    "[1] Get all student names\n" +
                    "[2] Get student names from a specific class\n" +
                    "[3] Add new students\n" +
                    "[4] Get staff information\n" +
                    "[5] Add new staff\n" +
                    "[6] Show how many teachers work per department\n" +
                    "[7] Show all student information\n" +
                    "[8] Show all active courses\n" +
                    "[9] Grade a student\n" +
                    "[0] End program");
                if (int.TryParse(Console.ReadLine(), out int menuChoice))
                {
                    switch (menuChoice)
                    {
                        case 1: //get all students
                            GetAllStudentsNames();
                            break;

                        case 2: //get all students from a specific class
                            GetStudentsFromChosenClass();
                            break;

                        case 3: //add new students
                            AddNewStudent();
                            break;

                        case 4: //get staff information
                            GetStaffInformation();
                            break;

                        case 5: //add new staff
                            AddNewStaff();
                            break;

                        case 6: //Show how many teachers work per department
                            ShowTeachersPerDepartment();
                            break;

                        case 7: //Show all student information
                            ShowAllStudentInformation();
                            break;

                        case 8: //Show all active courses
                            ShowActiveCourses();
                            break;

                        case 9: //Grade a student
                            GradeStudent();
                            break;

                        case 0: //end program
                            showMenu = false;
                            break;

                        default: //if user input is not 1-6
                            Console.WriteLine("Oops, please choose a valid number.");
                            break;
                    }
                }
                else //if user input is not a number
                {
                    Console.WriteLine("Oops, please choose a number!");
                }
            }
        }


        //----------methods for case 1: get all students----------//

        // Method for getting all students and sorting them by first or last name
        public static void GetAllStudentsNames()
        {
            string sortChoice = GetSortChoice(); //separate method to ask if they wish to sort on first or last name

            List<Student> students = OrderStudents(sortChoice); //separate method to create a list of ordered students

            DisplayStudents(students, sortChoice); //separate method for displaying the list with all students, sorted
        }


        //method for getting the choice to sort on first or last name
        public static string GetSortChoice()
        {
            string userChoiceName = ""; //start with an empty string

            //as long as the user has not written first or last, the loop continues
            while (userChoiceName != "first" && userChoiceName != "last")
            {
                Console.WriteLine("Do you wish to see the students ordered by first or last name?\n" +
                    "Please enter 'first' or 'last':");

                userChoiceName = Console.ReadLine().ToLower(); //save user input + ensure it works with(out) capital letters

                if (userChoiceName != "first" && userChoiceName != "last") //write error message is user input is not valid
                {
                    Console.WriteLine("Invalid choice. Please try again.\n");
                }
            }

            return userChoiceName;
        }

        //method to create the ordered students list
        public static List<Student> OrderStudents(string sortChoice)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            if (sortChoice == "first") //if user input is 'first'
            {
                //return a list of students ordered by their first name
                return context.Students
                    .OrderBy(student => student.FirstName)
                    .ToList();
            }
            else //if user input is 'last'
                 //we don't need to check here if sortChoice = last, since we already check the input in GetSortChoice method
            {
                //return a list of students ordered by their last name
                return context.Students
                .OrderBy(student => student.LastName)
                .ToList();
            }

        }

        //method for displaying all students
        public static void DisplayStudents(List<Student> students, string sortChoice)
        {
            Console.Clear();
            Console.WriteLine($"Student list ordered by {sortChoice} name:\n");

            foreach (Student student in students)
            {
                Console.WriteLine($"{student.FirstName} {student.LastName}");
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 2: get all students from a specific class----------//

        //method for showing all students and sort them by chosen class
        public static void GetStudentsFromChosenClass()
        {
            var classId = GetClassChoice(); //ask user which class they wish to see students of
            var sortChoice = GetSortChoice(); //ask user how they wish to sort the students (first or last name)
            var students = GetStudentsInClass(classId, sortChoice); //get students lists of the chosen class and order
            DisplayStudentsInClass(students, classId, sortChoice); //write out the students from the chosen class in the chosen order
        }


        //method for showing list with all classes
        public static void ShowAllClasses()
        {
            Console.Clear();
            Console.WriteLine("Overview of all classes:");

            using var context = new SveaSchoolDBContext();
            var classesList = context.Classes.ToList();

            foreach (Class Classes in classesList)
            {
                Console.WriteLine($"{Classes.ClassId}. {Classes.ClassName}");
            }
        }

        //method to let user choose the class they wish to see students of
        public static int GetClassChoice()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            int classId; //set classId as empty

            Console.Clear();
            ShowAllClasses(); //separate method that shows an overview of all classes

            while (true)
            {
                Console.WriteLine("\nWhich class do you wish to see?\n" + //ask user which class they wish to see students of
                    "Enter Class ID:");

                if (int.TryParse(Console.ReadLine(), out classId))
                {
                    //check if user input exists as a classId
                    var classExists = context.Classes
                        .Any(currentClass => currentClass.ClassId == classId);

                    if (classExists) //if user input is a valid classId, we return the classId value
                    {
                        return classId;
                    }
                }
                //if user input is not valid classId, let user try again
                Console.WriteLine("\nInvalid class ID. Please try again.");
            }
        }

        //method for getting all students
        public static List<Student> GetStudentsInClass(int classId, string sortChoice)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            //get all students with the chosen classId
            if (sortChoice == "first") //sorted by first name
            {
                return context.Students
                    .Where(student => student.ClassId == classId)
                    .OrderBy(student => student.FirstName)
                    .ToList();
            }
            else //sorted by last name
            {
                return context.Students
                    .Where(student => student.ClassId == classId)
                    .OrderBy(student => student.LastName)
                    .ToList();
            }
        }


        //method to display the students from the chosen class
        public static void DisplayStudentsInClass(List<Student> students, int classId, string sortChoice)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            //first or firstordefault both work, but have different error handling (felhantering)
            //we have already checked if the classId is valid in GetClassChoice method
            var chosenClass = context.Classes
                .First(currentClass => currentClass.ClassId == classId);

            Console.Clear();
            Console.WriteLine($"Students in class {chosenClass.ClassName}, ordered by {sortChoice} name:\n");

            foreach (Student student in students)
            {
                Console.WriteLine($"{student.FirstName} {student.LastName}");
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 3: add new students----------//

        //method for adding new student
        public static void AddNewStudent()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            Student newStudent = GetStudentInfo();
            context.Students.Add(newStudent);
            context.SaveChanges();

            Console.WriteLine($"Student {newStudent.FirstName} {newStudent.LastName} was successfully added!");

            Console.ReadKey();
            Console.Clear();
        }


        //method for getting all the info about the student that's to be added
        public static Student GetStudentInfo()
        {
            //ask user for data about student and validate it via separate ValidateStringInput method
            string firstName = ValidateStringInput("What is the first name of the student you wish to add?");
            string lastName = ValidateStringInput("What is the last name of the student you wish to add?");
            string email = ValidateStringInput("What is the email of the student you wish to add?");
            string phoneNumber = ValidateStringInput("What is the phone number of the student you wish to add?");
            string personalNumber = ValidateStringInput("What is the personal number of the student you wish to add?");

            //create new student object with the input given by the user
            Student newStudent = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phoneNumber,
                PersonalNumber = personalNumber
            };

            return newStudent;
        }


        //----------methods for case 4: get staff information----------//

        //method for getting staff information
        public static void GetStaffInformation()
        {
            int userStaffChoice = GetStaffChoice();

            List<Staff> staffMembers = GetStaffMembers(userStaffChoice);

            DisplayStaff(staffMembers);
        }


        //method for getting the user input if they wish to see info from all staff or only from a specific category
        //possible improvement: check if I can change the int to a string in GetStaffChoice and then change the switch case to if/else in GetStaffMembers method
        public static int GetStaffChoice()
        {
            Console.WriteLine(
                    "Which staff members do you wish to see the data of?\n" +
                    "[1] All staff members\n" +
                    "[2] Teachers\n" +
                    "[3] Administrator\n" +
                    "[4] Director");

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int userChoiceStaff))
                {
                    if (userChoiceStaff >= 1 && userChoiceStaff <= 4)
                    {
                        return userChoiceStaff;
                    }

                    Console.WriteLine("Please enter a number between 1 or 4.");
                }
                else
                {
                    Console.WriteLine("Please enter a number.");
                }
            }
        }


        //method for creating/filtering staff lists
        public static List<Staff> GetStaffMembers(int userStaffChoice)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            switch (userStaffChoice)
            {
                case 1: //all staff members
                    return context.Staff.ToList();

                case 2: //teachers only
                    return context.Staff
                        .Where(staff => staff.Role.Role1 == "Teacher")
                        .ToList();

                case 3: //administrator only
                    return context.Staff
                        .Where(staff => staff.Role.Role1 == "Administrator")
                        .ToList();

                case 4: //director only
                    return context.Staff
                        .Where(staff => staff.Role.Role1 == "Director")
                        .ToList();

                //I need a default value here to ensure every path returns a value,
                //despite never needing the default value since I already check the case numbers in GetStaffChoice()
                default:
                    return new List<Staff>();
            }
        }

        //method to display the staff info
        public static void DisplayStaff(List<Staff> staffMembers)
        {
            Console.Clear();

            foreach (var staff in staffMembers)
            {
                Console.WriteLine($"{staff.FirstName} {staff.LastName}");
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 5: add new staff----------//

        //method for adding new staff member
        public static void AddNewStaff()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            Staff newStaff = GetStaffInfo();
            context.Staff.Add(newStaff);
            context.SaveChanges();

            Console.WriteLine($"Staff member {newStaff.FirstName} {newStaff.LastName} was successfully added!");

            Console.ReadKey();
            Console.Clear();
        }

        //method for getting info about new staff member to be added
        public static Staff GetStaffInfo()
        {
            //ask user for data about student and validate it via separate ValidateStringInput method
            string firstName = ValidateStringInput("What is the first name of the staff member you wish to add?");
            string lastName = ValidateStringInput("What is the last name of the staff member you wish to add?");

            ShowAllRoles();
            int roleId = ValidateRoleId("What is the roleId of the staff member you wish to add?");

            //create new staff object with the input given by the user
            Staff newStaff = new Staff
            {
                FirstName = firstName,
                LastName = lastName,
                RoleId = roleId
            };

            return newStaff;
        }

        //method for showing all roles
        public static void ShowAllRoles()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            var roles = context.Roles.ToList(); //show a list of the available roles

            Console.WriteLine("Available roles:");

            foreach (Role role in roles)
            {
                Console.WriteLine($"{role.RoleId}. {role.Role1}");
            }
        }


        //----------methods for case 6: Show how many teachers work per department----------//

        //method to show the amount of teachers per department
        public static void ShowTeachersPerDepartment()
        {
            using var context = new SveaSchoolDBContext();//connect with database

            Console.Clear();

            var departments = context.Departments.ToList(); //store a list of all the departments in variable "departments"

            Console.WriteLine("Teachers per department:");

            foreach (var department in departments) //loop through all departments
            {
                var teacherCount = context.Staff
                    .Where(staff => staff.DepartmentId == department.DepartmentId //check for each teacher which department they belong to
                                 && staff.RoleId == 1) // + check if they are a teacher
                    .Count(); //count the amount of staff who fulfill the above mentioned requirements

                Console.WriteLine($"{department.Department1}: {teacherCount} teachers");
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 7: Show all student information----------//
        public static void ShowAllStudentInformation()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            Console.Clear();

            var students = context.Students.ToList(); //store a list of all the students in variable "students"

            foreach (var student in students) //loop through all students
            {
                //write out each student's name
                ShowStudentName(student);

                //show the student's class
                ShowStudentClass(student);

                //show the student's courses and grades
                ShowStudentCoursesWithGrades(student);

                //add whitespace between each student
                Console.WriteLine();
            }

            Console.ReadKey();
            Console.Clear();
        }


        //method to show name per student
        public static void ShowStudentName(Student student)
        {
            Console.WriteLine($"{student.StudentId}: {student.FirstName} {student.LastName}");
        }


        //method to show which class the student belongs to
        public static void ShowStudentClass(Student student)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            //get each student's class
            var studentClass = context.Classes
                .FirstOrDefault(currentClass => currentClass.ClassId == student.ClassId);

            //check if student is connected to a class and write out class name or not found
            if (studentClass != null)
            {
                Console.WriteLine($"Class: {studentClass.ClassName}");
            }
            else
            {
                Console.WriteLine("Class: Not assigned");
            }
        }


        //method to show all courses the student is enrolled in
        public static void ShowStudentCoursesWithGrades(Student student)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            //get all courses the student is enrolled in
            var studentRegistrations = context.CourseRegistrations
                .Where(registration => registration.StudentId == student.StudentId)
                .ToList();

            //check if student is registered for any courses and if not, write out message
            if (studentRegistrations.Count == 0)
            {
                Console.WriteLine("Courses: No courses registered");
            }

            foreach (var registration in studentRegistrations)
            {
                var course = context.Courses
                    .FirstOrDefault(currentCourse => currentCourse.CourseId == registration.CourseId);

                //check if student is connected to courses and write out course name or not found
                if (course != null)
                {
                    Console.WriteLine($"Course: {course.CourseName}");
                }
                else
                {
                    Console.WriteLine("Course: Not found");
                }

                //show the student's grade for this course
                ShowStudentGrade(student, registration);
            }
        }


        //method to show the student's grade for a specific course
        public static void ShowStudentGrade(Student student, CourseRegistration registration)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            //get the student's grade for the current course
            var gradeRecord = context.GradeRecords
                .FirstOrDefault(record => record.StudentId == student.StudentId
                                && record.CourseId == registration.CourseId);

            //check if a grade exists and write out the grade or not found
            if (gradeRecord != null)
            {
                var grade = context.Grades
                    .FirstOrDefault(currentGrade => currentGrade.GradeId == gradeRecord.GradeId);

                if (grade != null)
                {
                    Console.WriteLine($"Grade: {grade.Grade1}");
                }
                else
                {
                    Console.WriteLine("Grade: Not found");
                }
            }
            else
            {
                Console.WriteLine("Grade: Not assigned");
            }
        }


        //----------methods for case 8: Show all active courses----------//
        public static void ShowActiveCourses()
        {
            using var context = new SveaSchoolDBContext();//connect with database

            Console.Clear();

            //make a list of all the active courses
            var activeCourses = context.Courses
                .Where(course => course.IsActive == true)
                .ToList();

            Console.WriteLine("Active courses:");

            foreach (var course in activeCourses) //loop through all active courses
            {
                Console.WriteLine($"{course.CourseId}: {course.CourseName}"); //write out courseId and coursename of the active courses
            }

            Console.ReadKey();
            Console.Clear();
        }


        //----------methods for case 9: Grade a student----------//

        public static void GradeStudent()
        {
            try //try saving the grade
            {
                int studentId = GetStudentChoice(); //let the user select a student
                int courseId = GetCourseChoice(studentId); //let the user select a course

                //if student is not registered for any courses, go back to main menu as no grades can be given
                if (courseId == 0)
                {
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }

                //check if student already has a grade for this course
                if (CheckIfGradeExists(studentId, courseId))
                {
                    Console.WriteLine("This student already has a grade for the selected course.");

                    Console.ReadKey();
                    Console.Clear();
                    return;
                }

                int gradeId = GetGradeChoice(); //let the user select a grade
                int staffId = GetTeacherChoice(); //let the user select the teacher ID who gives the grade (is needed to save the graderecord in database)
                SaveStudentGrade(studentId, courseId, gradeId, staffId); //save the grade to the database
            }

            catch (Exception ex) //in case we cannot save the grade
            {
                    Console.WriteLine($"An error occurred while grading the student: {ex.Message}");
            }

            Console.ReadKey();
            Console.Clear();
        }

        //method to get the student ID choice
        public static int GetStudentChoice()
        {
            using var context = new SveaSchoolDBContext();//connect with database

            Console.Clear();

            var students = context.Students.ToList(); //store a list of all the students in variable "students"

            //show all student names
            foreach (var student in students)
            {
                ShowStudentName(student);
            }

            //validate that user input is a valid studentId via separate validation method
            int studentId = ValidateStudentId("Choose a student to grade. Please enter their student ID number: ");

            return studentId;
        }


        //method for letting the user choose a course to grade
        public static int GetCourseChoice(int studentId)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            Console.Clear();

            //get all course registrations belonging to the chosen student
            var studentRegistrations = context.CourseRegistrations
                .Where(registration => registration.StudentId == studentId)
                .ToList();

            //check if student is registered for any courses
            if (studentRegistrations.Count == 0)
            {
                Console.WriteLine("This student is not registered for any courses.");
                return 0;
            }

            foreach (var registration in studentRegistrations)
            {
                //get the course connected to the registration
                var course = context.Courses
                    .FirstOrDefault(currentCourse => currentCourse.CourseId == registration.CourseId);

                if (course != null)
                {
                    Console.WriteLine($"{course.CourseId}: {course.CourseName}");
                }
            }

            int courseId = ValidateCourseId(studentId, "Choose a course to grade. Please enter the course ID number:");

            return courseId;
        }

        //method to get the grade they wish to give
        public static int GetGradeChoice()
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            var grades = context.Grades.ToList(); //create list with all grades

            //show all grades with their gradeId
            foreach (var grade in grades)
            {
                Console.WriteLine($"{grade.GradeId}: {grade.Grade1}");
            }

            //ask user which grade they wish to use & validate the user input
            int gradeId = ValidateGradeId("Choose a grade to give. Please enter the grade ID number:");

            return gradeId;
        }

        //method for getting the teacher ID, as this is needed to save a graderecord in the database
        public static int GetTeacherChoice()
        {
            using var context = new SveaSchoolDBContext();

            // Get all staff members who are teachers
            var teachers = context.Staff
                .Where(staff => staff.Role.Role1 == "Teacher")
                .ToList();

            foreach (var teacher in teachers)
            {
                Console.WriteLine($"{teacher.StaffId}: {teacher.FirstName} {teacher.LastName}");
            }

            // Validate the selected teacher ID
            int staffId = ValidateTeacherId("Choose the teacher assigning the grade. Enter their staff ID:");

            return staffId;
        }


        //method for saving the student's grade in the database
        public static void SaveStudentGrade(int studentId, int courseId, int gradeId, int staffId)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            //create new graderecord object with the input given by the user
            var newGradeRecord = new GradeRecord
            {
                StudentId = studentId,
                CourseId = courseId,
                GradeId = gradeId,
                StaffId = staffId
            };

            //save the changes into the database
            context.GradeRecords.Add(newGradeRecord);
            context.SaveChanges();

            //get student grade info
            var student = context.Students
                .First(student => student.StudentId == studentId);

            var course = context.Courses
                .First(course => course.CourseId == courseId);

            var grade = context.Grades
                .First(grade => grade.GradeId == gradeId);

            //confirmation message that the student grade info was added
            Console.WriteLine($"You successfully graded the student: {student.FirstName} {student.LastName} " +
                $"with grade {grade.Grade1} for the course: {course.CourseName}");

            Console.ReadKey();
            Console.Clear();
        }


        //method to check if a student already has a grade for the chosen course
        public static bool CheckIfGradeExists(int studentId, int courseId)
        {
            using var context = new SveaSchoolDBContext();

            bool gradeExists = context.GradeRecords
                .Any(record => record.StudentId == studentId
                            && record.CourseId == courseId);

            return gradeExists;
        }

        //----------methods for validating----------//

        //method for validating string input
        public static string ValidateStringInput(string inputQuestion)
        {
            string userInput = ""; //start with empty user input

            while (string.IsNullOrWhiteSpace(userInput)) //as long as nothing is filled in, keep showing message to write info
            {
                Console.WriteLine(inputQuestion);
                userInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(userInput))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                }
            }

            return userInput; //if something is filled in, return user input
        }

        //method for validating integer input
        public static int ValidateIntInput(string inputQuestion)
        {
            while (true)
            {
                Console.WriteLine(inputQuestion);
                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int number))
                {
                    return number;
                }

                Console.WriteLine("Invalid input. Please enter a number.");
            }
        }

        //method for validating studentId
        public static int ValidateStudentId(string inputQuestion)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            while (true)
            {
                int studentId = ValidateIntInput(inputQuestion);

                //check if studentId exists in the database
                bool studentExists = context.Students
                    .Any(student => student.StudentId == studentId);

                if (studentExists)
                {
                    return studentId;
                }

                Console.WriteLine("Invalid student ID. Please try again.");
            }
        }

        //method for validating courseId
        public static int ValidateCourseId(int studentId, string inputQuestion)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            while (true)
            {
                int courseId = ValidateIntInput(inputQuestion);

                //check if the student is registered for the chosen course
                bool courseExists = context.CourseRegistrations
                    .Any(registration => registration.StudentId == studentId
                                      && registration.CourseId == courseId);

                if (courseExists)
                {
                    return courseId;
                }

                Console.WriteLine("Invalid course ID. Please try again.");
            }
        }


        //method for validating gradeId
        public static int ValidateGradeId(string inputQuestion)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            while (true)
            {
                int gradeId = ValidateIntInput(inputQuestion);

                //check if gradeId exists in the database
                bool gradeExists = context.Grades
                    .Any(grade => grade.GradeId == gradeId);

                if (gradeExists)
                {
                    return gradeId;
                }

                Console.WriteLine("Invalid grade ID. Please try again.");
            }
        }

        //method for validating teacherId
        public static int ValidateTeacherId(string inputQuestion)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            while (true)
            {
                int staffId = ValidateIntInput(inputQuestion);

                //check if teacherId exists in the database & if the ID belongs to a teacher, not to other type of staff
                bool teacherExists = context.Staff
                    .Any(staff => staff.StaffId == staffId
                           && staff.Role.Role1 == "Teacher");

                if (teacherExists)
                {
                    return staffId;
                }

                Console.WriteLine("Invalid staff ID. Please try again.");
            }
        }


        //method for validating roleId
        public static int ValidateRoleId(string inputQuestion)
        {
            using var context = new SveaSchoolDBContext(); //connect with database

            while (true)
            {
                int roleId = ValidateIntInput(inputQuestion);

                //check if roleId exists in the database
                bool roleExists = context.Roles
                    .Any(role => role.RoleId == roleId);

                if (roleExists)
                {
                    return roleId;
                }

                Console.WriteLine("Invalid role ID. Please try again.");
            }
        }
    }
}