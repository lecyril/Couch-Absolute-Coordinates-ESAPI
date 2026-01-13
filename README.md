# Couch Absolute Coordinates ESAPI Script

This **VARIAN ESAPI script** computes the **treatment couch absolute coordinates** for a VARIAN TrueBeam radiotherapy plan prepared in Eclipse.

This is a game-changer for anyone accustomed to manually computing couch coordinates or applying manual shifts from the tattooed isocenter. It significantly improves **workflow efficiency**, **speed**, and **safety** on the first treatment day.

---

## Using the Script

Three fixed reference points are defined on our **ORFIT carbon board**:

- Head  
- Thorax  
- Abdomen  

<img width="920" height="566" alt="Carbon board reference points" src="https://github.com/user-attachments/assets/da3837b3-e9c1-4f97-9d97-c0465a681e0f" />

In Eclipse, scroll to one of the three points and simply enter the displayed **Z-coordinate**.

<img width="783" height="650" alt="Entering Z-coordinate in Eclipse" src="https://github.com/user-attachments/assets/7641b29a-cbbe-46bc-9447-d423c0b9122e" />

The script then displays the **couch absolute coordinates**, which can be manually entered into *Treatment Preparation*.

Unfortunately, there is currently no way for VARIAN ESAPI to directly write these values back into the plan.

<img width="307" height="257" alt="Computed couch coordinates" src="https://github.com/user-attachments/assets/9c947435-e56e-482b-81a4-a0fd6714a7ef" />

---

## Features

- Supports **Head-First** and **Feet-First** patient positions  
- Independent of the **User Origin** position in the planning image  
- Independent of the **Isocenter** position within the patient  

---

## Adapting the Script to Your Local Practice

⚠️ **CAUTION**  
This script is designed specifically for our **ORFIT immobilization system** and will require adaptation for other manufacturers.

If you plan to adapt the code to another carbon board, please consider the following guidelines:

- Always index the carbon board at the **CT scanner**, i.e. place it at the same position on the CT couch
- Always index the carbon board at the **LINAC**
- Choose **three visible reference points** on the carbon board  
  (we selected points at the level of the patient’s head, shoulders, and abdomen)
- Replace the coordinates of `VVector Point1`, `Point2`, and `Point3` (LAT, VRT, LONG, in mm) at the beginning of the code  
  - The easiest approach is to place `Point1` on the **central axis**
- Determine the **LONG coordinate for Point1**  
  - A simple method is to use our value, run the script on a dummy plan with the isocenter placed exactly at *your* Point1, and compare the script output with the value obtained when centering the same Point1 on your carbon board at the LINAC isocenter
- Derive the **LONG** (and **LAT**, if applicable) coordinates for `Point2` and `Point3` by measuring their relative distances to `Point1`

---

## Disclaimer and Clinical Use

⚠️ **Important Notice**

This script is provided as a **workflow assistance tool** only. Before any clinical use, it **must be thoroughly validated** within your local environment.

Users are strongly encouraged to perform **extensive retrospective testing**, comparing the couch absolute coordinates computed by the script against **actual values used for real patients**. Validation should cover **all relevant treatment sites**, **patient orientations** (Head-First / Feet-First), **image orientations**, and any other clinical configurations used in routine practice.

This script is **not intended as a full replacement** for established **IGRT (Image-Guided Radiotherapy)** or **SGRT (Surface-Guided Radiotherapy)** procedures. All standard imaging, verification, and safety checks required by local clinical protocols must continue to be applied.

The responsibility for validation, commissioning, and clinical use of this script remains entirely with the end user and their institution.
