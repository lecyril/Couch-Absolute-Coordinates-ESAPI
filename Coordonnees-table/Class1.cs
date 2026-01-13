using System;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using VMS.TPS.Common.Model.API;
using VMS.TPS.Common.Model.Types;
[assembly: ESAPIScript(IsWriteable = true)]

namespace VMS.TPS
{
    public class Script
    {
        public Script()
        {
        }


        public void Execute(ScriptContext context)
        {
            var patient = context.Patient;
            var course = context.Course;
            var plan = context.PlanSetup;
            var structureSet = plan.StructureSet;
            var dose = plan.Dose;
            var prescription = plan.DosePerFraction;
            var beams = plan.Beams;

            //Position des trois points de référence sur le plateau ORFIT
            VVector Point1 = new VVector(0, 0, 840);
            VVector Point2 = new VVector(125, 0, 1110);
            VVector Point3 = new VVector(125, 0, 1400);

            patient.BeginModifications(); //Peut-être pas nécessaire, car on ne modifie rien

            var sb = new StringBuilder();
            sb.AppendLine($"Plan : {plan.Id}");

            //Orientation du CT : HeadFirstSupine, FeetFirstSupine, etc.
            var orientation = structureSet.Image.ImagingOrientation.ToString();
            sb.AppendLine("Orientation du patient : " + orientation);


            //Isocentre (coordonnées x,y,z en mm)
            var Beam1 = beams.FirstOrDefault();
            double IsocenterX = Beam1.IsocenterPosition.x;
            double IsocenterY = Beam1.IsocenterPosition.y;
            double IsocenterZ = Beam1.IsocenterPosition.z;
            //sb.AppendLine(string.Format("Isocentre (x,y,z) : ({0:F2}, {1:F2}, {2:F2}) mm", IsocenterX, IsocenterY, IsocenterZ));

            //Origine du système de coordonnées (coordonnées x,y,z en mm)
            double OriginX = structureSet.Image.Origin.x;
            double OriginY = structureSet.Image.Origin.y;
            double OriginZ = structureSet.Image.Origin.z;
            //sb.AppendLine(string.Format("Origine DICOM (x,y,z) : ({0:F2}, {1:F2}, {2:F2}) mm", OriginX, OriginY, OriginZ));

            //Origine utilisateur (coordonnées x,y,z en mm)
            double UserOriginX = structureSet.Image.UserOrigin.x;
            double UserOriginY = structureSet.Image.UserOrigin.y;
            double UserOriginZ = structureSet.Image.UserOrigin.z;
            //sb.AppendLine(string.Format("Origine utilisateur (x,y,z) : ({0:F2}, {1:F2}, {2:F2}) mm", OriginX, OriginY, OriginZ));

            //Origine DICOM (coordonnées x,y,z en mm)
            double DICOMOriginX = structureSet.Image.UserToDicom(new VVector(OriginX, OriginY, OriginZ), plan).x;
            double DICOMOriginY = structureSet.Image. UserToDicom(new VVector(OriginX, OriginY, OriginZ), plan).y;
            double DICOMOriginZ = structureSet.Image.UserToDicom(new VVector(OriginX, OriginY, OriginZ), plan).z;
            //sb.AppendLine(string.Format("Origine DICOM (x,y,z) : ({0:F2}, {1:F2}, {2:F2}) mm", DICOMOriginX, DICOMOriginY, DICOMOriginZ));
            
            //Origine Utilisateur DICOM (coordonnées x,y,z en mm)
            double DICOMUserOriginX = structureSet.Image.UserToDicom(new VVector(UserOriginX, UserOriginY, UserOriginZ), plan).x;
            double DICOMUserOriginY = structureSet.Image.UserToDicom(new VVector(UserOriginX, UserOriginY, UserOriginZ), plan).y;
            double DICOMUserOriginZ = structureSet.Image.UserToDicom(new VVector(UserOriginX, UserOriginY, UserOriginZ), plan).z;
            //sb.AppendLine(string.Format("Origine DICOM (x,y,z) : ({0:F2}, {1:F2}, {2:F2}) mm", DICOMUserOriginX, DICOMUserOriginY, DICOMUserOriginZ));


            //Transformation des coordonnées en celles affichées dans Eclipse
            //Trust me, bro ;-)

            //Décalage p.r. à l'origine tel qu'affiché dans Eclipse (coordonnées x,y,z en mm)
            double OffsetX = DICOMOriginX - OriginX;
            double OffsetY = DICOMOriginY - OriginY;
            double OffsetZ = DICOMOriginZ - OriginZ;
            if (orientation == "FeetFirstSupine" || orientation == "FeetFirstProne" || orientation == "FeetFirstDecubitusRight" || orientation == "FeetFirstDecubitusLeft")
            {
                OffsetX = -DICOMOriginX - OriginX; //Inversion de l'axe X pour les orientations pieds en avant
                OffsetZ = -DICOMOriginZ - OriginZ; //Inversion de l'axe Z pour les orientations pieds en avant
            }
            sb.AppendLine();
            sb.AppendLine(string.Format("Décalage p.r. à l'origine (x,y,z) : ({0:F2}, {1:F2}, {2:F2}) cm", OffsetX/10, OffsetY/10, OffsetZ/10));

            //Isocentre corrigé par le décalage (coordonnées x,y,z en mm)
            double CorrectedIsocenterX = IsocenterX - OffsetX;
            double CorrectedIsocenterY = IsocenterY - OffsetY;
            double CorrectedIsocenterZ = IsocenterZ - OffsetZ;
            if (orientation == "FeetFirstSupine" || orientation == "FeetFirstProne" || orientation == "FeetFirstDecubitusRight" || orientation == "FeetFirstDecubitusLeft")
            {
                CorrectedIsocenterX = -IsocenterX - OffsetX; //Inversion de l'axe X pour les orientations pieds en avant
                CorrectedIsocenterZ = -IsocenterZ - OffsetZ; //Inversion de l'axe Z pour les orientations pieds en avant
            }
            sb.AppendLine(string.Format("Isocentre Eclipse (x,y,z) : ({0:F2}, {1:F2}, {2:F2}) cm", CorrectedIsocenterX / 10, CorrectedIsocenterY / 10, CorrectedIsocenterZ / 10));



            //Calcul des coordonnées de table en cm en fonction du Point choisi, de l'isocentre corrigé et du décalage p.r. à l'origine
         
            // --- Fenêtre utilisateur --- Merci ChatGPT ♥
            var win = new InputWindow();
            bool? result = win.ShowDialog();

            if (result != true)
            {
                MessageBox.Show("Opération annulée.");
                return;
            }

            string selected = win.SelectedPoint;
            double zscroll = win.ZScroll;

            sb.AppendLine("Point choisi : " + selected);
            sb.AppendLine("Coordonnée z (cm) : " + zscroll.ToString("F2"));

            //Sélection du point ORFIT
            VVector PointChoisi = Point1;
            if (selected == "Point2") PointChoisi = Point2;
            else if (selected == "Point3") PointChoisi = Point3;

            double couchVERT = (-74 - OffsetY - CorrectedIsocenterY) / 10;
            double couchLONG = (zscroll*10 - CorrectedIsocenterZ + PointChoisi.z) / 10;
            double couchLAT = (-PointChoisi.x - OffsetX - CorrectedIsocenterX + PointChoisi.x) / 10;

            if (couchLAT<0)
            {
                couchLAT = 1000+couchLAT; //Inversion de l'axe LAT pour les orientations pieds en avant
            }
            sb.AppendLine();
            sb.AppendLine("Couch VERT (cm) : " + couchVERT.ToString("F1"));
            sb.AppendLine("Couch LONG (cm) : " + couchLONG.ToString("F1"));
            sb.AppendLine("Couch LAT (cm) : " + couchLAT.ToString("F1"));

            //Manque encore :
            //- écriture des coordonnées de table dans les propriétés de chaque faisceau

            //Affichage des résultats à l'utilisateur
            MessageBox.Show(sb.ToString());



        }
    }
}
public class InputWindow : Window
{
    public string SelectedPoint { get; private set; }
    public double ZScroll { get; private set; }

    ComboBox combo;
    TextBox text;

    public InputWindow()
    {
        Title = "Paramètres du calcul";
        Width = 300;
        Height = 200;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var stack = new StackPanel { Margin = new Thickness(10) };

        stack.Children.Add(new Label { Content = "Choisir le point :" });

        combo = new ComboBox();
        combo.Items.Add("Point1");
        combo.Items.Add("Point2");
        combo.Items.Add("Point3");
        combo.SelectedIndex = 0;
        stack.Children.Add(combo);

        stack.Children.Add(new Label { Content = "Entrer la coordonnée Z du point (cm) :" });

        text = new TextBox();
        text.Text = "0";
        stack.Children.Add(text);

        var button = new Button { Content = "Valider", Margin = new Thickness(0, 10, 0, 0) };
        button.Click += Button_Click;
        stack.Children.Add(button);

        Content = stack;
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        SelectedPoint = combo.SelectedItem.ToString();

        if (!double.TryParse(text.Text, out double z))
        {
            MessageBox.Show("Erreur : la coordonnée doit être un nombre !");
            return;
        }

        ZScroll = z;
        DialogResult = true;
        Close();
    }
}