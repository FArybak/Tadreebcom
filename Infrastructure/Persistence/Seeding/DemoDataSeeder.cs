using Application.Common;
using Application.Common.Constants;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Seeding
{
    public sealed class DemoDataSeeder(
        ApplicationDbContext db,
        IPasswordHasher hasher,
        TimeProvider timeProvider,
        ILogger<DemoDataSeeder> logger)
    {
        public const string DemoPassword = "Password1";

        public async Task SeedAsync(CancellationToken ct = default)
        {
            if (await db.Students.AnyAsync(ct) || await db.TrainingProviders.AnyAsync(ct))
            {
                logger.LogInformation("Demo data skipped: the database already contains data.");
                return;
            }

            var today = timeProvider.Today();
            var hash = hasher.Hash(DemoPassword);   // one hash shared by every demo account

            // studentN@gmail.com
            Student S(int n, string major, string university = "Al-Balqa Applied University") => new()
            {
                Username = $"student{n}",
                FirstName = "Student",
                LastName = n.ToString(),
                Email = $"student{n}@gmail.com",
                PasswordHash = hash,
                PhoneNumber = $"07911100{n:00}",
                University = university,
                Major = major
            };

            // companyN@gmail.com
            TrainingProvider C(int n, string name, string industry, string city, ProviderStatus status,
                               string description, string? website = null) => new()
                               {
                                   ProviderName = name,
                                   ProviderType = industry,
                                   Location = city,
                                   ContactEmail = $"company{n}@gmail.com",
                                   PhoneNumber = "065551234",
                                   Website = website,
                                   Description = description,
                                   PasswordHash = hash,
                                   Status = status
                               };

            Internship I(TrainingProvider company, string title, string major, string city, string workType,
                         string category, InternshipStatus status, int max, DateOnly? deadline, string nature) => new()
                         {
                             Provider = company,
                             Title = title,
                             Slug = title.ToSlug(),
                             TargetMajor = major,
                             Location = city,
                             WorkType = workType,
                             Category = category,
                             Status = status,
                             MaxApplicants = max,
                             ApplicationDeadline = deadline,
                             TrainingNature = nature
                         };

            InternshipApplication A(Student student, Internship internship, ApplicationStatus status) =>
                new() { Student = student, Internship = internship, Status = status };

            SavedInternship Save(Student student, Internship internship) =>
                new() { Student = student, Internship = internship };

            // ---------- Students ----------
            var student1 = S(1, "Computer Science");
            var student2 = S(2, "Computer Science");
            var student3 = S(3, "Software Engineering", "Jordan University of Science and Technology");
            var student4 = S(4, "Cybersecurity");
            var student5 = S(5, "Cybersecurity", "Yarmouk University");
            var student6 = S(6, "Data Science");
            var student7 = S(7, "Data Science");
            var student8 = S(8, "Graphic Design", "Yarmouk University");
            var student9 = S(9, "Electrical Engineering");
            var student10 = S(10, "Computer Science");
            Student[] students =
                [student1, student2, student3, student4, student5, student6, student7, student8, student9, student10];

            // ---------- Companies ----------
            var company1 = C(1, "Company 1", "Software Development", "Amman", ProviderStatus.Approved,
                "Product company building web and mobile applications.", "https://company1.example.com");
            var company2 = C(2, "Company 2", "IT Services", "Amman", ProviderStatus.Approved,
                "Security operations and penetration testing services.", "https://company2.example.com");
            var company3 = C(3, "Company 3", "IT Services", "Irbid", ProviderStatus.Approved,
                "Analytics and machine learning consultancy.");
            var company4 = C(4, "Company 4", "Marketing", "Amman", ProviderStatus.Approved,
                "Branding and digital design studio.", "https://company4.example.com");
            var company5 = C(5, "شركة 5", "Software Development", "Irbid", ProviderStatus.Approved,
                "شركة برمجيات تعمل في تطوير الأنظمة والتطبيقات.");   // an Arabic name, to show Arabic in lists and CSV reports
            var company6 = C(6, "Company 6", "Telecommunications", "Aqaba", ProviderStatus.Approved,
                "Network infrastructure and managed IT support.");
            var company7 = C(7, "Company 7", "Software Development", "Zarqa", ProviderStatus.Pending,
                "Waiting for admin approval.");
            var company8 = C(8, "Company 8", "Other", "Amman", ProviderStatus.Pending,
                "Waiting for admin approval.");
            var company9 = C(9, "Company 9", "Other", "Salt", ProviderStatus.Rejected,
                "Rejected by the admin.");
            TrainingProvider[] companies =
                [company1, company2, company3, company4, company5, company6, company7, company8, company9];

            // ---------- Internships ----------
            var backend = I(company1, "Backend Developer Intern", "Computer Science", "Amman", "Remote", "Web",
                InternshipStatus.Approved, 3, today.AddDays(30), "Build REST APIs with ASP.NET Core and SQL Server.");
            var frontend = I(company1, "Frontend Developer Intern", "Software Engineering", "Amman", "Hybrid", "Web",
                InternshipStatus.Approved, 2, today.AddDays(20), "Build responsive interfaces with JavaScript.");
            var qa = I(company1, "QA Engineer Intern", "Software Engineering", "Amman", "On-site", "Testing",
                InternshipStatus.Full, 1, today.AddDays(15), "Write test plans and automate regression tests.");
            var soc = I(company2, "SOC Analyst Intern", "Cybersecurity", "Amman", "On-site", "Security",
                InternshipStatus.Approved, 2, today.AddDays(25), "Monitor alerts and investigate incidents.");
            var penTest = I(company2, "Penetration Testing Intern", "Cybersecurity", "Amman", "Hybrid", "Security",
                InternshipStatus.Pending, 2, today.AddDays(40), "Assist in web application security assessments.");
            var dataAnalyst = I(company3, "Data Analyst Intern", "Data Science", "Irbid", "Hybrid", "Data",
                InternshipStatus.Approved, 3, today.AddDays(14), "Clean data and build dashboards.");
            var ml = I(company3, "Machine Learning Intern", "Data Science", "Irbid", "Remote", "Data",
                InternshipStatus.Approved, 2, null, "Train and evaluate models on real datasets.");
            var graphic = I(company4, "Graphic Design Intern", "Graphic Design", "Amman", "On-site", "Design",
                InternshipStatus.Approved, 2, today.AddDays(10), "Create brand assets and social media designs.");
            var uiux = I(company4, "UI/UX Design Intern", "Graphic Design", "Amman", "Hybrid", "Design",
                InternshipStatus.Closed, 2, today.AddDays(5), "Design and test app prototypes.");
            var fullStack = I(company5, "Full Stack Development Intern", "Computer Science", "Irbid", "Hybrid", "Web",
                InternshipStatus.Approved, 4, today.AddDays(45), "Work on both the front end and the back end.");
            var mobile = I(company5, "Mobile App Intern", "Software Engineering", "Irbid", "Remote", "Mobile",
                InternshipStatus.Rejected, 2, today.AddDays(30), "Rejected by the admin: description too vague.");
            var network = I(company6, "Network Engineer Intern", "Electrical Engineering", "Aqaba", "On-site", "Networking",
                InternshipStatus.Approved, 2, today.AddDays(7), "Configure and monitor network equipment.");
            var itSupport = I(company6, "IT Support Intern", "Computer Science", "Aqaba", "On-site", "Support",
                InternshipStatus.Approved, 2, today.AddDays(-3), "Deadline has passed: shows how expired listings behave.");
            Internship[] internships =
                [backend, frontend, qa, soc, penTest, dataAnalyst, ml, graphic, uiux, fullStack, mobile, network, itSupport];

            // ---------- Applications ----------
            // Seat counts stay consistent: the Full internship has exactly its one accepted student,
            // student7 has exactly 5 pending applications (the limit), and Backend/Frontend have pending
            // applicants so capacity can be exhausted live.
            InternshipApplication[] applications =
            [
                A(student1, backend, ApplicationStatus.Approved),
                A(student1, fullStack, ApplicationStatus.Pending),
                A(student1, itSupport, ApplicationStatus.Rejected),

                A(student2, backend, ApplicationStatus.Pending),
                A(student2, frontend, ApplicationStatus.Pending),
                A(student2, qa, ApplicationStatus.Approved),

                A(student3, frontend, ApplicationStatus.Approved),
                A(student3, backend, ApplicationStatus.Pending),

                A(student4, soc, ApplicationStatus.Approved),
                A(student5, soc, ApplicationStatus.Pending),

                A(student6, dataAnalyst, ApplicationStatus.Approved),
                A(student6, ml, ApplicationStatus.Pending),

                A(student7, dataAnalyst, ApplicationStatus.Pending),
                A(student7, ml, ApplicationStatus.Pending),
                A(student7, backend, ApplicationStatus.Pending),
                A(student7, fullStack, ApplicationStatus.Pending),
                A(student7, graphic, ApplicationStatus.Pending),

                A(student8, graphic, ApplicationStatus.Pending),
                A(student8, uiux, ApplicationStatus.Approved),

                A(student9, network, ApplicationStatus.Pending),
                A(student10, frontend, ApplicationStatus.Pending)
            ];

            // ---------- Saved internships ----------
            SavedInternship[] saved =
            [
                Save(student1, frontend), Save(student1, dataAnalyst),
                Save(student2, soc),
                Save(student3, backend), Save(student3, fullStack),
                Save(student10, backend), Save(student10, fullStack), Save(student10, dataAnalyst)
            ];

            db.Students.AddRange(students);
            db.TrainingProviders.AddRange(companies);
            db.Internships.AddRange(internships);
            db.Applications.AddRange(applications);
            db.SavedInternships.AddRange(saved);

            await db.SaveChangesAsync(ct);   // one call, so one transaction

            logger.LogInformation(
                "Demo data created: {Students} students, {Companies} companies, {Internships} internships, " +
                "{Applications} applications. Every demo account uses the password {Password}.",
                students.Length, companies.Length, internships.Length, applications.Length, DemoPassword);
        }
    }
}