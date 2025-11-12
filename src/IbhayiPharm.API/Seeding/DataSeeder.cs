using IbhayiPharm.Data;
using IbhayiPharm.Models.Entities;
using IbhayiPharm.Business.Security;

namespace IbhayiPharm.API.Seeding;

public class DataSeeder
{
    public static void SeedTestData(PharmacyDbContext context)
    {
        // Check if data already seeded
        if (context.Pharmacies.Any())
            return;

        var passwordHasher = new PasswordHasher();

        // Seed Pharmacy
        var pharmacy = new Pharmacy
        {
            Name = "Ibhayi Pharmacy",
            HealthCouncilRegistrationNumber = "HCR-2024-001",
            PhysicalAddress = "123 Main Street, Ibhayi, Nelson Mandela Bay, 6210",
            ContactNumber = "+27 41 234 5678",
            EmailAddress = "info@ibhayipharmacy.com",
            WebsiteUrl = "https://www.ibhayipharmacy.com",
            CreatedAt = DateTime.UtcNow
        };
        context.Pharmacies.Add(pharmacy);

        // Seed Active Ingredients (from ONP400 test data)
        var ingredients = new[]
        {
            new ActiveIngredient { Name = "Pylorazine" },
            new ActiveIngredient { Name = "Vaspril" },
            new ActiveIngredient { Name = "Zentropine" },
            new ActiveIngredient { Name = "Histarelin" },
            new ActiveIngredient { Name = "Lorvexamine" },
            new ActiveIngredient { Name = "Aterolazine" },
            new ActiveIngredient { Name = "Bronchomid" },
            new ActiveIngredient { Name = "Alveclear" },
            new ActiveIngredient { Name = "Epidraxol" },
            new ActiveIngredient { Name = "Cortizane" },
            new ActiveIngredient { Name = "Glycetrol" },
            new ActiveIngredient { Name = "Somnexil" },
            new ActiveIngredient { Name = "Calcitrine" },
            new ActiveIngredient { Name = "Phospholax" },
            new ActiveIngredient { Name = "Virocelin" },
            new ActiveIngredient { Name = "Immubrine" },
            new ActiveIngredient { Name = "Trosamine" },
            new ActiveIngredient { Name = "Velocidine" },
            new ActiveIngredient { Name = "Nexorin" },
            new ActiveIngredient { Name = "Zyphralex" },
            new ActiveIngredient { Name = "Cardionol" },
            new ActiveIngredient { Name = "Alveretol" },
            new ActiveIngredient { Name = "Xylogran" },
            new ActiveIngredient { Name = "Fematrix" },
            new ActiveIngredient { Name = "Plastorin" },
            new ActiveIngredient { Name = "Seralox" },
            new ActiveIngredient { Name = "Quantrel" },
            new ActiveIngredient { Name = "Myvetrin" },
            new ActiveIngredient { Name = "Draxolene" },
            new ActiveIngredient { Name = "Veltraxin" }
        };
        context.ActiveIngredients.AddRange(ingredients);
        context.SaveChanges();

        // Seed Dosage Forms (extended with Powder used in the PDF)
        var dosageForms = new[]
        {
            new DosageForm { Name = "Tablet" },
            new DosageForm { Name = "Capsule" },
            new DosageForm { Name = "Suspension" },
            new DosageForm { Name = "Syrup" },
            new DosageForm { Name = "Lotion" },
            new DosageForm { Name = "Spray" },
            new DosageForm { Name = "Gel" },
            new DosageForm { Name = "Suppository" },
            new DosageForm { Name = "Injectable" },
            new DosageForm { Name = "Drops" },
            new DosageForm { Name = "IV Drip" },
            new DosageForm { Name = "Powder" }
        };
        context.DosageForms.AddRange(dosageForms);
        context.SaveChanges();

        // Seed Suppliers (from ONP400 test data)
        var suppliers = new[]
        {
            new MedicationSupplier
            {
                Name = "NovaCure",
                ContactPersonName = "Davie Jones",
                ContactPersonEmail = "davie@example.com",
                ContactPersonPhone = "",
                Address = "",
                CreatedAt = DateTime.UtcNow
            },
            new MedicationSupplier
            {
                Name = "HelixMed",
                ContactPersonName = "Nicky Mostert",
                ContactPersonEmail = "nmostert@mandela.ac.za",
                ContactPersonPhone = "",
                Address = "",
                CreatedAt = DateTime.UtcNow
            },
            new MedicationSupplier
            {
                Name = "VitaGenix",
                ContactPersonName = "Matimu Vuqa",
                ContactPersonEmail = "matimu@example.com",
                ContactPersonPhone = "",
                Address = "",
                CreatedAt = DateTime.UtcNow
            },
            new MedicationSupplier
            {
                Name = "Apex Biomed",
                ContactPersonName = "Lulu Ndhambi",
                ContactPersonEmail = "lulu@example.com",
                ContactPersonPhone = "",
                Address = "",
                CreatedAt = DateTime.UtcNow
            },
            new MedicationSupplier
            {
                Name = "CuraNova",
                ContactPersonName = "Pharmacy Manager Group Member",
                ContactPersonEmail = "manager@curanova.example.com",
                ContactPersonPhone = "",
                Address = "",
                CreatedAt = DateTime.UtcNow
            }
        };
        context.MedicationSuppliers.AddRange(suppliers);
        context.SaveChanges();

        // Seed Medications (first 15 items from PDF)
        var medications = new[]
        {
            new Medication
            {
                Name = "CardioVex",
                Schedule = 6,
                DosageFormId = dosageForms.First(d => d.Name=="Tablet").Id,
                SupplierId = suppliers.First(s => s.Name=="NovaCure").Id,
                CurrentSalesPrice = 29.99m,
                ReorderLevel = 100,
                QuantityOnHand = 90,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "Neurocalm",
                Schedule = 2,
                DosageFormId = dosageForms.First(d => d.Name=="Tablet").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 15.50m,
                ReorderLevel = 110,
                QuantityOnHand = 100,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "Allerfree Duo",
                Schedule = 0,
                DosageFormId = dosageForms.First(d => d.Name=="Powder").Id,
                SupplierId = suppliers.First(s => s.Name=="VitaGenix").Id,
                CurrentSalesPrice = 7.99m,
                ReorderLevel = 150,
                QuantityOnHand = 100,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "GastroEase",
                Schedule = 3,
                DosageFormId = dosageForms.First(d => d.Name=="Tablet").Id,
                SupplierId = suppliers.First(s => s.Name=="Apex Biomed").Id,
                CurrentSalesPrice = 19.99m,
                ReorderLevel = 400,
                QuantityOnHand = 470,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "Respivent",
                Schedule = 3,
                DosageFormId = dosageForms.First(d => d.Name=="Tablet").Id,
                SupplierId = suppliers.First(s => s.Name=="CuraNova").Id,
                CurrentSalesPrice = 10.00m,
                ReorderLevel = 300,
                QuantityOnHand = 490,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "Dermagard",
                Schedule = 3,
                DosageFormId = dosageForms.First(d => d.Name=="Tablet").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 51.50m,
                ReorderLevel = 600,
                QuantityOnHand = 790,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "Metaborex",
                Schedule = 4,
                DosageFormId = dosageForms.First(d => d.Name=="Tablet").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 36.99m,
                ReorderLevel = 0,
                QuantityOnHand = 0,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "Sleeptraze",
                Schedule = 2,
                DosageFormId = dosageForms.First(d => d.Name=="Tablet").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 19.90m,
                ReorderLevel = 100,
                QuantityOnHand = 110,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "OsteoFlex",
                Schedule = 3,
                DosageFormId = dosageForms.First(d => d.Name=="Suspension").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 23.50m,
                ReorderLevel = 200,
                QuantityOnHand = 210,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "Immunexin",
                Schedule = 6,
                DosageFormId = dosageForms.First(d => d.Name=="Injectable").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 67.99m,
                ReorderLevel = 200,
                QuantityOnHand = 190,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "CardioPlus",
                Schedule = 6,
                DosageFormId = dosageForms.First(d => d.Name=="IV Drip").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 44.50m,
                ReorderLevel = 500,
                QuantityOnHand = 600,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "AllerCalm",
                Schedule = 6,
                DosageFormId = dosageForms.First(d => d.Name=="IV Drip").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 34.99m,
                ReorderLevel = 400,
                QuantityOnHand = 410,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "RespirAid",
                Schedule = 6,
                DosageFormId = dosageForms.First(d => d.Name=="Injectable").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 41.50m,
                ReorderLevel = 100,
                QuantityOnHand = 100,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "DermaClear",
                Schedule = 6,
                DosageFormId = dosageForms.First(d => d.Name=="Lotion").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 67.99m,
                ReorderLevel = 100,
                QuantityOnHand = 200,
                CreatedAt = DateTime.UtcNow
            },
            new Medication
            {
                Name = "OsteoPrime",
                Schedule = 6,
                DosageFormId = dosageForms.First(d => d.Name=="Capsule").Id,
                SupplierId = suppliers.First(s => s.Name=="HelixMed").Id,
                CurrentSalesPrice = 19.99m,
                ReorderLevel = 100,
                QuantityOnHand = 400,
                CreatedAt = DateTime.UtcNow
            }
        };
        context.Medications.AddRange(medications);
        context.SaveChanges();

        // Seed Medication Ingredients (map by name from the active ingredient list)
        var mi = new List<MedicationIngredient>();
        void AddIngredient(string medName, string ingredientName, string strength)
        {
            var med = medications.FirstOrDefault(m => m.Name == medName);
            var ai = ingredients.FirstOrDefault(a => a.Name == ingredientName);
            if (med != null && ai != null)
                mi.Add(new MedicationIngredient { MedicationId = med.Id, ActiveIngredientId = ai.Id, Strength = strength });
        }

        AddIngredient("CardioVex", "Aterolazine", "18mg");
        AddIngredient("Neurocalm", "Vaspril", "2mg");
        AddIngredient("Neurocalm", "Zentropine", "50mg");
        AddIngredient("Allerfree Duo", "Histarelin", "325mg");
        AddIngredient("Allerfree Duo", "Lorvexamine", "453.6g");
        AddIngredient("GastroEase", "Pylorazine", "5mg");
        AddIngredient("Respivent", "Bronchomid", "100mg");
        AddIngredient("Respivent", "Alveclear", "25mg");
        AddIngredient("Dermagard", "Epidraxol", "1mg");
        AddIngredient("Dermagard", "Cortizane", "2mg");
        AddIngredient("Metaborex", "Glycetrol", "10mg");
        AddIngredient("Sleeptraze", "Somnexil", "45mg");
        AddIngredient("OsteoFlex", "Calcitrine", "200mg");
        AddIngredient("OsteoFlex", "Phospholax", "250mg");
        AddIngredient("Immunexin", "Virocelin", "20mg");
        AddIngredient("Immunexin", "Immubrine", "30mg");
        AddIngredient("CardioPlus", "Calcitrine", "50mg");
        AddIngredient("CardioPlus", "Aterolazine", "30mg");
        AddIngredient("AllerCalm", "Histarelin", "50mg");
        AddIngredient("RespirAid", "Bronchomid", "20mg");
        AddIngredient("DermaClear", "Epidraxol", "20mg");
        AddIngredient("OsteoPrime", "Calcitrine", "20mg");

        context.MedicationIngredients.AddRange(mi);
        context.SaveChanges();

        // Seed Doctors (from PDF)
        var doctors = new[]
        {
            new Doctor
            {
                Name = "Peter",
                Surname = "Mashaba",
                PracticeNumber = "MED/2024/001",
                ContactNumber = "+27 41 111 2222",
                EmailAddress = "dr.mashaba@medical.co.za",
                CreatedAt = DateTime.UtcNow
            },
            new Doctor
            {
                Name = "Mary",
                Surname = "Van Der Merwe",
                PracticeNumber = "MED/2024/002",
                ContactNumber = "+27 41 333 4444",
                EmailAddress = "dr.vandermerwe@medical.co.za",
                CreatedAt = DateTime.UtcNow
            },
            new Doctor
            {
                Name = "Ahmed",
                Surname = "Hassan",
                PracticeNumber = "MED/2024/003",
                ContactNumber = "+27 41 555 6666",
                EmailAddress = "dr.hassan@medical.co.za",
                CreatedAt = DateTime.UtcNow
            },
            new Doctor
            {
                Name = "Elizabeth",
                Surname = "Smith",
                PracticeNumber = "MED/2024/004",
                ContactNumber = "+27 41 777 8888",
                EmailAddress = "dr.smith@medical.co.za",
                CreatedAt = DateTime.UtcNow
            },
            new Doctor
            {
                Name = "James",
                Surname = "Nkomo",
                PracticeNumber = "MED/2024/005",
                ContactNumber = "+27 41 999 0000",
                EmailAddress = "dr.nkomo@medical.co.za",
                CreatedAt = DateTime.UtcNow
            }
        };
        context.Doctors.AddRange(doctors);
        context.SaveChanges();

        // Seed Pharmacists
        var pharmacist1 = new Pharmacist
        {
            FirstName = "Thandi",
            LastName = "Mthembu",
            Email = "thandi@ibhayipharmacy.com",
            Username = "thandi@ibhayipharmacy.com",
            IdNumber = "7505015633081",
            CellphoneNumber = "+27 82 111 2222",
            HealthCouncilRegistrationNumber = "PHAR/2024/001",
            PasswordHash = passwordHasher.HashPassword("Mthembu123!"),
            Role = UserRole.Pharmacist,
            IsActive = true,
            FirstTimeLogin = true,
            CreatedAt = DateTime.UtcNow
        };

        var pharmacist2 = new Pharmacist
        {
            FirstName = "David",
            LastName = "Molefe",
            Email = "david@ibhayipharmacy.com",
            Username = "david@ibhayipharmacy.com",
            IdNumber = "8003025634082",
            CellphoneNumber = "+27 82 333 4444",
            HealthCouncilRegistrationNumber = "PHAR/2024/002",
            PasswordHash = passwordHasher.HashPassword("Molefe123!"),
            Role = UserRole.Pharmacist,
            IsActive = true,
            FirstTimeLogin = true,
            CreatedAt = DateTime.UtcNow
        };

        var pharmacist3 = new Pharmacist
        {
            FirstName = "Lerato",
            LastName = "Ndlovu",
            Email = "lerato@ibhayipharmacy.com",
            Username = "lerato@ibhayipharmacy.com",
            IdNumber = "8201015634093",
            CellphoneNumber = "+27 82 444 5555",
            HealthCouncilRegistrationNumber = "PHAR/2024/003",
            PasswordHash = passwordHasher.HashPassword("Ndlovu123!"),
            Role = UserRole.Pharmacist,
            IsActive = true,
            FirstTimeLogin = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Pharmacists.AddRange(pharmacist1, pharmacist2, pharmacist3);
        pharmacy.ResponsiblePharmacistId = pharmacist1.Id;
        context.SaveChanges();

        // Update pharmacy responsible pharmacist
        context.Pharmacies.Update(pharmacy);
        context.SaveChanges();

        // Seed Pharmacy Manager
        var manager = new PharmacyManager
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "manager@ibhayipharmacy.com",
            Username = "manager@ibhayipharmacy.com",
            IdNumber = "7001015033082",
            CellphoneNumber = "+27 82 555 6666",
            PasswordHash = passwordHasher.HashPassword("Doe123!"),
            Role = UserRole.Manager,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        context.PharmacyManagers.Add(manager);
        context.SaveChanges();

        // Seed Customers
        var customer1 = new Customer
        {
            FirstName = "Joseph",
            LastName = "Mthembu",
            Email = "joseph.mthembu@example.com",
            Username = "joseph.mthembu@example.com",
            IdNumber = "8908125634089",
            CellphoneNumber = "+27 82 777 8888",
            Allergies = "Paracetamol, Aspirin",
            DateOfBirth = new DateTime(1989, 8, 12),
            PasswordHash = passwordHasher.HashPassword("Customer@123"),
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var customer2 = new Customer
        {
            FirstName = "Grace",
            LastName = "Dlamini",
            Email = "grace.dlamini@example.com",
            Username = "grace.dlamini@example.com",
            IdNumber = "9103045634090",
            CellphoneNumber = "+27 82 999 1111",
            Allergies = "Ibuprofen",
            DateOfBirth = new DateTime(1991, 3, 4),
            PasswordHash = passwordHasher.HashPassword("Customer@456"),
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var customer3 = new Customer
        {
            FirstName = "Michael",
            LastName = "Johnson",
            Email = "michael.johnson@example.com",
            Username = "michael.johnson@example.com",
            IdNumber = "8705215634091",
            CellphoneNumber = "+27 82 222 3333",
            Allergies = "Cetirizine",
            DateOfBirth = new DateTime(1987, 5, 21),
            PasswordHash = passwordHasher.HashPassword("Customer@789"),
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Customers.AddRange(customer1, customer2, customer3);
        context.SaveChanges();

        // Seed Prescriptions
        var prescription1 = new Prescription
        {
            CustomerId = customer1.Id,
            DoctorId = doctors[0].Id,
            PharmacistId = pharmacist1.Id,
            PrescriptionPdfPath = "/prescriptions/patient1_2024.pdf",
            PrescriptionDate = DateTime.UtcNow.AddDays(-5),
            Status = PrescriptionStatus.Submitted,
            TotalAmount = 200.00m,
            CreatedAt = DateTime.UtcNow.AddDays(-5)
        };

        prescription1.Medications.Add(new PrescriptionMedication
        {
            MedicationId = medications[1].Id,
            Quantity = 2,
            Instructions = "Take one tablet twice daily",
            NumberOfRepeats = 3,
            RemainingRepeats = 2
        });

        var prescription2 = new Prescription
        {
            CustomerId = customer2.Id,
            DoctorId = doctors[1].Id,
            PharmacistId = pharmacist2.Id,
            PrescriptionPdfPath = "/prescriptions/patient2_2024.pdf",
            PrescriptionDate = DateTime.UtcNow.AddDays(-3),
            Status = PrescriptionStatus.ReadyForCollection,
            TotalAmount = 375.00m,
            ReadyForCollectionDate = DateTime.UtcNow.AddDays(-1),
            CreatedAt = DateTime.UtcNow.AddDays(-3)
        };

        prescription2.Medications.Add(new PrescriptionMedication
        {
            MedicationId = medications[2].Id,
            Quantity = 3,
            Instructions = "Take one capsule three times daily",
            NumberOfRepeats = 2,
            RemainingRepeats = 1
        });

        context.Prescriptions.AddRange(prescription1, prescription2);
        context.SaveChanges();

        // Seed Orders
        var order1 = new Order
        {
            OrderNumber = "ORD-20240115-ABC12345",
            CustomerId = customer1.Id,
            OrderDate = DateTime.UtcNow.AddDays(-2),
            Status = OrderStatus.Processing,
            TotalAmount = 200.00m,
            CreatedAt = DateTime.UtcNow.AddDays(-2)
        };

        order1.Items.Add(new OrderItem
        {
            PrescriptionId = prescription1.Id,
            OrderDate = DateTime.UtcNow.AddDays(-2)
        });

        context.Orders.Add(order1);
        context.SaveChanges();

        Console.WriteLine("Test data seeded successfully!");
    }
}
