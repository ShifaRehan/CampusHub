using System;
using System.Collections.Generic;
using CampusHub.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusHub.Server.Data;

using Program = CampusHub.Server.Models.Program;

public partial class UniversityContext : DbContext
{
    public UniversityContext(DbContextOptions<UniversityContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<Assessment> Assessments { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Building> Buildings { get; set; }

    public virtual DbSet<ClassSchedule> ClassSchedules { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseOffering> CourseOfferings { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<FeeStructure> FeeStructures { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<GradeScale> GradeScales { get; set; }

    public virtual DbSet<Guardian> Guardians { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<Program> Programs { get; set; }

    public virtual DbSet<ProgramCourse> ProgramCourses { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<Scholarship> Scholarships { get; set; }

    public virtual DbSet<Semester> Semesters { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentMark> StudentMarks { get; set; }

    public virtual DbSet<StudentScholarship> StudentScholarships { get; set; }

    public virtual DbSet<VwAttendanceShortage> VwAttendanceShortages { get; set; }

    public virtual DbSet<VwClassTimetable> VwClassTimetables { get; set; }

    public virtual DbSet<VwFeeDefaulter> VwFeeDefaulters { get; set; }

    public virtual DbSet<VwStudentTranscript> VwStudentTranscripts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__AppUser__1788CCAC30F194E7");

            entity.ToTable("AppUser", "Security");

            entity.HasIndex(e => e.Username, "UQ__AppUser__536C85E459C52D54").IsUnique();

            entity.HasIndex(e => e.PersonId, "UQ__AppUser__AA2FFB84EEF64F01").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Person).WithOne(p => p.AppUser)
                .HasForeignKey<AppUser>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AppUser__PersonI__58D1301D");

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__UserRole__RoleID__5D95E53A"),
                    l => l.HasOne<AppUser>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__UserRole__UserID__5CA1C101"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId").HasName("PK__UserRole__AF27604F2DBD126E");
                        j.ToTable("UserRole", "Security");
                        j.IndexerProperty<int>("UserId").HasColumnName("UserID");
                        j.IndexerProperty<int>("RoleId").HasColumnName("RoleID");
                    });
        });

        modelBuilder.Entity<Assessment>(entity =>
        {
            entity.HasKey(e => e.AssessmentId).HasName("PK__Assessme__3D2BF83E301B14B5");

            entity.ToTable("Assessment", "Enrollment");

            entity.HasIndex(e => e.OfferingId, "IX_Assessment_Offering");

            entity.Property(e => e.AssessmentId).HasColumnName("AssessmentID");
            entity.Property(e => e.OfferingId).HasColumnName("OfferingID");
            entity.Property(e => e.TotalMarks).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Weightage).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Offering).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.OfferingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Assessmen__Offer__1F98B2C1");
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("PK__Attendan__8B69263C043E6968");

            entity.ToTable("Attendance", "Enrollment");

            entity.HasIndex(e => new { e.EnrollmentId, e.ClassDate }, "UQ__Attendan__024CAB33D3AD8C75").IsUnique();

            entity.Property(e => e.AttendanceId).HasColumnName("AttendanceID");
            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.Enrollment).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Attendanc__Enrol__1BC821DD");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__AuditLog__A17F23B8C319CB53");

            entity.ToTable("AuditLog", "Security");

            entity.Property(e => e.AuditId).HasColumnName("AuditID");
            entity.Property(e => e.Action)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ChangedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(suser_sname())");
            entity.Property(e => e.NewValue)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.OldValue)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.TableName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Building>(entity =>
        {
            entity.HasKey(e => e.BuildingId).HasName("PK__Building__5463CDE4008C62FD");

            entity.ToTable("Building", "Facility");

            entity.HasIndex(e => e.Name, "UQ__Building__737584F6C1942EFC").IsUnique();

            entity.Property(e => e.BuildingId).HasColumnName("BuildingID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ClassSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__ClassSch__9C8A5B694AD83AAA");

            entity.ToTable("ClassSchedule", "Enrollment");

            entity.HasIndex(e => e.OfferingId, "IX_Schedule_Offering");

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.DayOfWeek)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.OfferingId).HasColumnName("OfferingID");
            entity.Property(e => e.RoomId).HasColumnName("RoomID");

            entity.HasOne(d => d.Offering).WithMany(p => p.ClassSchedules)
                .HasForeignKey(d => d.OfferingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ClassSche__Offer__0D7A0286");

            entity.HasOne(d => d.Room).WithMany(p => p.ClassSchedules)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ClassSche__RoomI__0E6E26BF");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Course__C92D71876CB55074");

            entity.ToTable("Course", "Academic");

            entity.HasIndex(e => e.DepartmentId, "IX_Course_Department");

            entity.HasIndex(e => e.Code, "UQ__Course__A25C5AA70D0BD7A7").IsUnique();

            entity.Property(e => e.CourseId).HasColumnName("CourseID");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Department).WithMany(p => p.Courses)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Course__Departme__5812160E");

            entity.HasMany(d => d.Courses).WithMany(p => p.PrerequisiteCourses)
                .UsingEntity<Dictionary<string, object>>(
                    "CoursePrerequisite",
                    r => r.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CoursePre__Cours__5BE2A6F2"),
                    l => l.HasOne<Course>().WithMany()
                        .HasForeignKey("PrerequisiteCourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CoursePre__Prere__5CD6CB2B"),
                    j =>
                    {
                        j.HasKey("CourseId", "PrerequisiteCourseId").HasName("PK__CoursePr__E09340CD89DCB986");
                        j.ToTable("CoursePrerequisite", "Academic");
                        j.IndexerProperty<int>("CourseId").HasColumnName("CourseID");
                        j.IndexerProperty<int>("PrerequisiteCourseId").HasColumnName("PrerequisiteCourseID");
                    });

            entity.HasMany(d => d.PrerequisiteCourses).WithMany(p => p.Courses)
                .UsingEntity<Dictionary<string, object>>(
                    "CoursePrerequisite",
                    r => r.HasOne<Course>().WithMany()
                        .HasForeignKey("PrerequisiteCourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CoursePre__Prere__5CD6CB2B"),
                    l => l.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CoursePre__Cours__5BE2A6F2"),
                    j =>
                    {
                        j.HasKey("CourseId", "PrerequisiteCourseId").HasName("PK__CoursePr__E09340CD89DCB986");
                        j.ToTable("CoursePrerequisite", "Academic");
                        j.IndexerProperty<int>("CourseId").HasColumnName("CourseID");
                        j.IndexerProperty<int>("PrerequisiteCourseId").HasColumnName("PrerequisiteCourseID");
                    });
        });

        modelBuilder.Entity<CourseOffering>(entity =>
        {
            entity.HasKey(e => e.OfferingId).HasName("PK__CourseOf__3500D7CD1DB454C1");

            entity.ToTable("CourseOffering", "Enrollment");

            entity.HasIndex(e => e.CourseId, "IX_Offering_Course");

            entity.HasIndex(e => e.InstructorId, "IX_Offering_Instructor");

            entity.HasIndex(e => e.SemesterId, "IX_Offering_Semester");

            entity.Property(e => e.OfferingId).HasColumnName("OfferingID");
            entity.Property(e => e.CourseId).HasColumnName("CourseID");
            entity.Property(e => e.InstructorId).HasColumnName("InstructorID");
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");

            entity.HasOne(d => d.Course).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CourseOff__Cours__07C12930");

            entity.HasOne(d => d.Instructor).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.InstructorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CourseOff__Instr__09A971A2");

            entity.HasOne(d => d.Semester).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CourseOff__Semes__08B54D69");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BCDE8E5250A");

            entity.ToTable("Department", "Academic");

            entity.HasIndex(e => e.FacultyId, "IX_Department_Faculty");

            entity.HasIndex(e => e.Name, "UQ__Departme__737584F6D8B466CD").IsUnique();

            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.FacultyId).HasColumnName("FacultyID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Faculty).WithMany(p => p.Departments)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Departmen__Facul__4E88ABD4");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04FF1B8DB9546");

            entity.ToTable("Employee", "People");

            entity.HasIndex(e => e.DepartmentId, "IX_Employee_Department");

            entity.HasIndex(e => e.PersonId, "UQ__Employee__AA2FFB849F1A1378").IsUnique();

            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.Designation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmployeeType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Salary).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Department).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Employee__Depart__72C60C4A");

            entity.HasOne(d => d.Person).WithOne(p => p.Employee)
                .HasForeignKey<Employee>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Employee__Person__71D1E811");
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.EnrollmentId).HasName("PK__Enrollme__7F6877FB126A5955");

            entity.ToTable("Enrollment", "Enrollment", tb => tb.HasTrigger("trg_Enrollment_Capacity"));

            entity.HasIndex(e => e.OfferingId, "IX_Enroll_Offering");

            entity.HasIndex(e => new { e.StudentId, e.OfferingId }, "UQ__Enrollme__F1952704F467AAE8").IsUnique();

            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.EnrollDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.OfferingId).HasColumnName("OfferingID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Active");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Offering).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.OfferingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Enrollmen__Offer__151B244E");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Enrollmen__Stude__14270015");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.FacultyId).HasName("PK__Faculty__306F636EDB816791");

            entity.ToTable("Faculty", "Academic");

            entity.HasIndex(e => e.Name, "UQ__Faculty__737584F628945DC8").IsUnique();

            entity.Property(e => e.FacultyId).HasColumnName("FacultyID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FeeStructure>(entity =>
        {
            entity.HasKey(e => e.FeeStructureId).HasName("PK__FeeStruc__DDDC2564A0ED576F");

            entity.ToTable("FeeStructure", "Finance");

            entity.HasIndex(e => new { e.ProgramId, e.SemesterId }, "UQ__FeeStruc__B56650228A544A3A").IsUnique();

            entity.Property(e => e.FeeStructureId).HasColumnName("FeeStructureID");
            entity.Property(e => e.OtherCharges).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");
            entity.Property(e => e.TuitionFee).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Program).WithMany(p => p.FeeStructures)
                .HasForeignKey(d => d.ProgramId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FeeStruct__Progr__3A4CA8FD");

            entity.HasOne(d => d.Semester).WithMany(p => p.FeeStructures)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FeeStruct__Semes__3B40CD36");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.EnrollmentId).HasName("PK__Grade__7F6877FB2AF9CBCB");

            entity.ToTable("Grade", "Enrollment", tb => tb.HasTrigger("trg_Grade_Audit"));

            entity.Property(e => e.EnrollmentId)
                .ValueGeneratedNever()
                .HasColumnName("EnrollmentID");
            entity.Property(e => e.FinalPercentage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.GradePoints).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.LetterGrade)
                .HasMaxLength(2)
                .IsUnicode(false);

            entity.HasOne(d => d.Enrollment).WithOne(p => p.Grade)
                .HasForeignKey<Grade>(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Grade__Enrollmen__2CF2ADDF");

            entity.HasOne(d => d.LetterGradeNavigation).WithMany(p => p.Grades)
                .HasForeignKey(d => d.LetterGrade)
                .HasConstraintName("FK__Grade__LetterGra__2EDAF651");
        });

        modelBuilder.Entity<GradeScale>(entity =>
        {
            entity.HasKey(e => e.LetterGrade).HasName("PK__GradeSca__BC0CE0588D6B9D31");

            entity.ToTable("GradeScale", "Enrollment");

            entity.Property(e => e.LetterGrade)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.GradePoints).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.MaxPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MinPercent).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<Guardian>(entity =>
        {
            entity.HasKey(e => e.GuardianId).HasName("PK__Guardian__0A5E1B7BA82671D7");

            entity.ToTable("Guardian", "People");

            entity.HasIndex(e => e.StudentId, "IX_Guardian_Student");

            entity.Property(e => e.GuardianId).HasColumnName("GuardianID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Relation)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Student).WithMany(p => p.Guardians)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Guardian__Studen__778AC167");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__Invoice__D796AAD51C2DC995");

            entity.ToTable("Invoice", "Finance");

            entity.HasIndex(e => new { e.StudentId, e.SemesterId }, "UQ__Invoice__F2861A63C346AF4A").IsUnique();

            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Unpaid");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Semester).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invoice__Semeste__42E1EEFE");

            entity.HasOne(d => d.Student).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invoice__Student__41EDCAC5");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payment__9B556A58B44ADEB1");

            entity.ToTable("Payment", "Finance", tb => tb.HasTrigger("trg_Payment_UpdateInvoice"));

            entity.HasIndex(e => e.InvoiceId, "IX_Payment_Invoice");

            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.Method)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PaymentDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Invoice).WithMany(p => p.Payments)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payment__Invoice__489AC854");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.PersonId).HasName("PK__Person__AA2FFB852011431D");

            entity.ToTable("Person", "People");

            entity.HasIndex(e => new { e.FirstName, e.LastName }, "IX_Person_Name");

            entity.HasIndex(e => e.Email, "UQ__Person__A9D105346E8B2771").IsUnique();

            entity.HasIndex(e => e.Cnic, "UQ__Person__AA570FD4ACAE6E50").IsUnique();

            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Address)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Cnic)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CNIC");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Program>(entity =>
        {
            entity.HasKey(e => e.ProgramId).HasName("PK__Program__7525603871014F9E");

            entity.ToTable("Program", "Academic");

            entity.HasIndex(e => e.DepartmentId, "IX_Program_Department");

            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.DegreeLevel)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Department).WithMany(p => p.Programs)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Program__Departm__5165187F");
        });

        modelBuilder.Entity<ProgramCourse>(entity =>
        {
            entity.HasKey(e => new { e.ProgramId, e.CourseId }).HasName("PK__ProgramC__19B7B7203941DF46");

            entity.ToTable("ProgramCourse", "Academic");

            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.CourseId).HasColumnName("CourseID");
            entity.Property(e => e.IsMandatory).HasDefaultValue(true);

            entity.HasOne(d => d.Course).WithMany(p => p.ProgramCourses)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProgramCo__Cours__4F47C5E3");

            entity.HasOne(d => d.Program).WithMany(p => p.ProgramCourses)
                .HasForeignKey(d => d.ProgramId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProgramCo__Progr__4E53A1AA");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Role__8AFACE3AE7F25EC2");

            entity.ToTable("Role", "Security");

            entity.HasIndex(e => e.RoleName, "UQ__Role__8A2B6160AF58D9C5").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.RoleName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.RoomId).HasName("PK__Room__32863919854EA6B5");

            entity.ToTable("Room", "Facility");

            entity.HasIndex(e => new { e.BuildingId, e.RoomNo }, "UQ__Room__E74BA8FF3C186CB3").IsUnique();

            entity.Property(e => e.RoomId).HasColumnName("RoomID");
            entity.Property(e => e.BuildingId).HasColumnName("BuildingID");
            entity.Property(e => e.RoomNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RoomType)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Building).WithMany(p => p.Rooms)
                .HasForeignKey(d => d.BuildingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Room__BuildingID__7E37BEF6");
        });

        modelBuilder.Entity<Scholarship>(entity =>
        {
            entity.HasKey(e => e.ScholarshipId).HasName("PK__Scholars__853EC21C794A26EF");

            entity.ToTable("Scholarship", "Finance");

            entity.Property(e => e.ScholarshipId).HasColumnName("ScholarshipID");
            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Semester>(entity =>
        {
            entity.HasKey(e => e.SemesterId).HasName("PK__Semester__043301BD3CD1478B");

            entity.ToTable("Semester", "Enrollment");

            entity.HasIndex(e => e.Name, "UQ__Semester__737584F644600A74").IsUnique();

            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__32C52A79FFCC1BC6");

            entity.ToTable("Student", "People", tb => tb.HasTrigger("trg_Student_SoftDelete"));

            entity.HasIndex(e => e.ProgramId, "IX_Student_Program");

            entity.HasIndex(e => e.PersonId, "UQ__Student__AA2FFB84257109D1").IsUnique();

            entity.HasIndex(e => e.RollNumber, "UQ__Student__E9F06F166FF3A806").IsUnique();

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.AdmissionDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.ProgramId).HasColumnName("ProgramID");
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Person).WithOne(p => p.Student)
                .HasForeignKey<Student>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Student__PersonI__6A30C649");

            entity.HasOne(d => d.Program).WithMany(p => p.Students)
                .HasForeignKey(d => d.ProgramId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Student__Program__6B24EA82");
        });

        modelBuilder.Entity<StudentMark>(entity =>
        {
            entity.HasKey(e => new { e.EnrollmentId, e.AssessmentId }).HasName("PK__StudentM__8CBAC878DEF5D7C6");

            entity.ToTable("StudentMark", "Enrollment");

            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.AssessmentId).HasColumnName("AssessmentID");
            entity.Property(e => e.ObtainedMarks).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Assessment).WithMany(p => p.StudentMarks)
                .HasForeignKey(d => d.AssessmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentMa__Asses__2645B050");

            entity.HasOne(d => d.Enrollment).WithMany(p => p.StudentMarks)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentMa__Enrol__25518C17");
        });

        modelBuilder.Entity<StudentScholarship>(entity =>
        {
            entity.HasKey(e => new { e.StudentId, e.ScholarshipId, e.SemesterId }).HasName("PK__StudentS__5692F55999690CD6");

            entity.ToTable("StudentScholarship", "Finance");

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.ScholarshipId).HasColumnName("ScholarshipID");
            entity.Property(e => e.SemesterId).HasColumnName("SemesterID");

            entity.HasOne(d => d.Scholarship).WithMany(p => p.StudentScholarships)
                .HasForeignKey(d => d.ScholarshipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentSc__Schol__3587F3E0");

            entity.HasOne(d => d.Semester).WithMany(p => p.StudentScholarships)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentSc__Semes__367C1819");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentScholarships)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentSc__Stude__3493CFA7");
        });

        modelBuilder.Entity<VwAttendanceShortage>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_AttendanceShortage", "Enrollment");

            entity.Property(e => e.AttendancePercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StudentName)
                .HasMaxLength(101)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwClassTimetable>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ClassTimetable", "Enrollment");

            entity.Property(e => e.Building)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DayOfWeek)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Instructor)
                .HasMaxLength(101)
                .IsUnicode(false);
            entity.Property(e => e.RoomNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Semester)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwFeeDefaulter>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_FeeDefaulters", "Finance");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Balance).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.Paid).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StudentName)
                .HasMaxLength(101)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwStudentTranscript>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_StudentTranscript", "Enrollment");

            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FinalPercentage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.GradePoints).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.LetterGrade)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Semester)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.StudentName)
                .HasMaxLength(101)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
