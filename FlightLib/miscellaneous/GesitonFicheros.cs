using FlightLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using FlightLib.Base_de_Datos;

// Aquesta classe s'encarrega de gestionar la lectura i escriptura de fitxers
// Proporciona mètodes per carregar els vols des d'un fitxer
// També manté un estat intern que indica l'èxit o el fracàs de l'última operació amb el fitxer

namespace FlightLib
{
    public class GesitonFicheros
    {
        MethodChecker checker;
        FlightPlanList planList;
        string file;
        int i;
        string companyPersistenceError;
        string fileError;
        string validationError;

        public string CompanyPersistenceError
        {
            get { return companyPersistenceError; }
        }

        // Inicialitza el gestor amb la ruta del fitxer que s'utilitzarà.
        public void GestionarFicheros(string file)
        {
            this.checker = new MethodChecker();
            this.file = file;
            i = 0;
            companyPersistenceError = null;
            fileError = null;
            validationError = null;
        }
        
        // Llegeix els vols del fitxer, valida les dades i els retorna en una llista.
        public FlightPlanList CargarVuelosDesdeFichero()
        {
            try
            {
                FlightPlanList plan = new FlightPlanList();
                FlightCompanyRepository companyRepository = new FlightCompanyRepository();
                bool hasLines = false;
                int lineNumber = 0;

                using (StreamReader lector = new StreamReader(file))
                {
                    string linea;
                    while ((linea = lector.ReadLine()) != null)
                    {
                        lineNumber++;
                        if (string.IsNullOrWhiteSpace(linea))
                        {
                            continue;
                        }

                        hasLines = true;
                        string[] fields;
                        if (linea.Contains("\t"))
                        {
                            fields = linea.Split('\t');
                        }
                        else
                        {
                            string[] tokens = linea.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                            if (tokens.Length < 6)
                            {
                                i = 4;
                                fileError = "Línia " + lineNumber + ": calen almenys les sis dades bàsiques del vol.";
                                return null;
                            }

                            if (tokens.Length == 6)
                            {
                                fields = tokens;
                            }
                            else
                            {
                                fields = new string[9];
                                Array.Copy(tokens, 0, fields, 0, 6);
                                fields[8] = tokens[tokens.Length - 1];
                                fields[7] = tokens[tokens.Length - 2];
                                fields[6] = string.Join(" ", tokens.Skip(6).Take(tokens.Length - 8));
                            }
                        }

                        if (fields.Length != 6 && fields.Length != 9)
                        {
                            i = 4;
                            fileError = "Línia " + lineNumber + ": el format ha de tenir sis camps antics o nou camps amb companyia.";
                            return null;
                        }

                        string id = fields[0].Trim();
                        double vel = ParseNumber(fields[1]);
                        double Xinicial = ParseNumber(fields[2]);
                        double Yinicial = ParseNumber(fields[3]);
                        double Xfinal = ParseNumber(fields[4]);
                        double Yfinal = ParseNumber(fields[5]);
                        string companyName = fields.Length == 9 ? fields[6].Trim() : string.Empty;
                        string telephone = fields.Length == 9 ? fields[7].Trim() : string.Empty;
                        string email = fields.Length == 9 ? fields[8].Trim() : string.Empty;
                        bool anyCompanyField = !string.IsNullOrWhiteSpace(companyName) ||
                            !string.IsNullOrWhiteSpace(telephone) || !string.IsNullOrWhiteSpace(email);
                        bool allCompanyFields = !string.IsNullOrWhiteSpace(companyName) &&
                            !string.IsNullOrWhiteSpace(telephone) && !string.IsNullOrWhiteSpace(email);

                        validationError = checker.check_id(id);
                        if (validationError == "0") validationError = checker.check_vel(vel);
                        if (validationError == "0") validationError = checker.check_pos(Xinicial, Yinicial, Xfinal, Yfinal);
                        if (validationError == "0" && anyCompanyField && !allCompanyFields)
                        {
                            validationError = "Cal indicar nom, telèfon i correu de la companyia, o deixar-los tots buits.";
                        }
                        if (validationError == "0" && allCompanyFields) validationError = checker.check_email(email);
                        if (validationError == "0" && allCompanyFields) validationError = checker.check_telephone(telephone);

                        if (validationError != "0")
                        {
                            i = 3;
                            fileError = "Línia " + lineNumber + ": " + validationError;
                            validationError = null;
                            return null;
                        }

                        FlightPlan nouVol = new FlightPlan(id, Xinicial, Yinicial, Xfinal, Yfinal, vel,
                            companyName, telephone, email);

                        if (plan.AddFlightPlan(nouVol) != 0)
                        {
                            i = 2;
                            fileError = "El fitxer supera el màxim de vols que es poden carregar.";
                            return null;
                        }

                        if (allCompanyFields)
                        {
                            try
                            {
                                companyRepository.AddOrUpdateCompany(new FlightCompanies
                                {
                                    Name = companyName,
                                    Telephone = telephone,
                                    Email = email
                                });
                            }
                            catch (Exception ex)
                            {
                                companyPersistenceError = ex.Message;
                            }
                        }
                    }
                }

                if (!hasLines)
                {
                    i = -1;
                    return null;
                }

                i = companyPersistenceError == null ? 1 : 5;
                return plan;
            }
            catch (Exception ex)
            {
                i = 4;
                fileError = validationError != null && validationError != "0"
                    ? validationError
                    : ex.Message;
                validationError = null;
                return null;
            }
        }

        // Desa al fitxer els plans de vol rebuts.
        public void GuardarVuelos(string ruta, IEnumerable<FlightPlan> plan) 
        {
            if (string.IsNullOrWhiteSpace(ruta)) throw new ArgumentException("Cal indicar la ruta del fitxer.", "ruta");
            if (plan == null) throw new ArgumentNullException("plan");

            using (StreamWriter escritor = new StreamWriter(ruta))
            {
                foreach (FlightPlan vuelo in plan)
                {
                    Position inicio = vuelo.GetinitialPosition();
                    Position destino = vuelo.GetfinalPosition();
                    escritor.WriteLine(string.Join("\t",
                        vuelo.Getid(),
                        vuelo.GetVelocidad().ToString(CultureInfo.InvariantCulture),
                        inicio.GetX().ToString(CultureInfo.InvariantCulture),
                        inicio.GetY().ToString(CultureInfo.InvariantCulture),
                        destino.GetX().ToString(CultureInfo.InvariantCulture),
                        destino.GetY().ToString(CultureInfo.InvariantCulture),
                        vuelo.GetCompanyName() ?? string.Empty,
                        vuelo.GetCompanyTelephone() ?? string.Empty,
                        vuelo.GetCompanyEmail() ?? string.Empty));
                }
            }
        }

        private double ParseNumber(string value)
        {
            double number;
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number) ||
                double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out number))
            {
                return number;
            }

            throw new FormatException("El fitxer conté un valor numèric no vàlid.");
        }

        // Retorna un missatge que descriu l'estat de l'última operació amb el fitxer.
        public string EstadoFichero() 
        {
            if (i == -1) return "El fitxer està buit.";
            else if (i == 1) return "El vol esta en el Flight plan list correctament";
            else if (i == 2) return "La llista de vols està plena.";
            else if (i == 3) return string.IsNullOrWhiteSpace(fileError) ? "Les dades del vol no són correctes." : fileError;
            else if (i == 4) return string.IsNullOrWhiteSpace(fileError) ? "El fitxer no segueix el format esperat." : fileError;
            else if (i == 5) return "Vols carregats, però no s'han pogut desar totes les companyies a la base de dades: " + companyPersistenceError;
            else return "Error inexperado";
        }
    }
}
