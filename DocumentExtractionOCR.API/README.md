# Document Extraction OCR API

A .NET 8 Web API that extracts data from invoice and Explanation of Benefits (EOB) images.

The project uses OpenCV for image preprocessing, Tesseract for OCR, JSON-configured regex rules for field extraction, and CSV for output.

## Features

- Supports PNG, JPG, JPEG, TIFF, and TIF files
- Processes one image or a local folder of images
- Tries multiple OpenCV preprocessing methods
- Selects the OCR result with the highest confidence
- Identifies invoices and EOBs
- Extracts fields using JSON-configured regex
- Normalizes dates and monetary values
- Returns JSON and creates CSV files
- Includes Swagger for API testing

## Processing Flow

```text
Image
  ↓
OpenCV preprocessing
  ↓
Tesseract OCR
  ↓
Select best OCR result
  ↓
Identify document type
  ↓
Extract fields with regex
  ↓
Normalize values
  ↓
Return JSON and create CSV
```

## Supported Documents

### Invoices

Examples of extracted fields:

- Invoice number
- Invoice date
- Due date
- Customer and vendor information
- Subtotal
- Discount
- Tax
- Total due
- Payment and bank information

### Explanation of Benefits

Examples of extracted fields:

- EOB and claim numbers
- Member and group IDs
- Provider name and NPI
- Service dates
- Billed and allowed amounts
- Plan payment
- Patient responsibility
- Payment details

All sample documents use fictional data.

## Technologies

- .NET 8
- ASP.NET Core Web API
- C#
- OpenCvSharp
- Tesseract OCR
- JSON
- Regular expressions
- Swagger
- CSV

## Running the Project

1. Open `DocumentExtractionOCR.API.sln` in Visual Studio 2022.
2. Make sure `tessdata/eng.traineddata` is available in the output folder.
3. Set `DocumentExtractionOCR.API` as the startup project.
4. Run the project.
5. Open Swagger using the URL shown by Visual Studio.

## API Endpoints

### Extract One File

```http
POST /api/Document/extract-file
```

Upload the image using the form field:

```text
file
```

### Extract a Local Directory

```http
POST /api/Document/extract-directory?directoryPath=<local-path>
```

This endpoint is intended for local development only.

### View Document Types

```http
GET /api/Config/document-types
```

## JSON Configuration

Document types and extraction rules are stored in:

```text
Domain/Configuration/
```

New fields and layouts can be added by updating the JSON files instead of changing the main OCR workflow.

## OCR Normalization

The project handles common OCR formatting issues such as:

```text
579.0 6   → 579.06
789. 44   → 789.44
4.625.00  → 4625.00
```

## Current Limitations

- No authentication is included
- The directory endpoint should remain local-only
- OCR accuracy depends on image quality
- Some fields may be blank when OCR cannot read the text
- Automated tests have not been added yet
- The project is a proof of concept, not a production healthcare system

## Future Improvements

- Add xUnit tests
- Add structured logging
- Add field confidence scores
- Add invoice total validation
- Restrict directory access
- Add a review interface for extracted data

## Project Summary

Built a .NET 8 OCR API that uses OpenCV and Tesseract to process invoice and EOB images, selects the strongest OCR result, and extracts structured fields using JSON-configured regex rules.

## Disclaimer

All invoice, patient, claim, provider, payment, and banking information in this project is fictional.
