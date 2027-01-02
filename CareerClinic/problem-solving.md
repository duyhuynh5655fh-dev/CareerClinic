# Problem Solving & Technical Design

<details>
<summary><strong>Problem 1: workflow for AI-Powered CV & Cover Letter Generation</strong></summary>

### Problem
I'm stuck on designing a workflow that uses AI to generate tailored CVs and cover letters for users based on job descriptions

### Proposed Solution
AI CV & Cover Letter Generation Pipeline.

Services: Core is Orchestrator component

Extraction -> Matching -> Security(hide sen-info) -> CVGeneration -> Security(return sen-info) -> Review -> DocumentGeneration

1. Job Description Extraction
    Extract job title, company info, responsibilities, required skills, and necessary documents.
    -> Input: JobPostingExtractionRequest:Model -> output: JobPostingDto:Model
2. Portfolio Selection & Matching
    Select relevant portfolio based on job requirements.
    -> Input: selected portfolio items -> output: CVGenerationContext:Model - contain UserProfile:Model, UserPortfolio:Model, JobPostingDto:Model
3. Sensitive Information Anonymization
    Replace personal information with unique placeholders before sending data to the AI.
    -> Input: CVGenerationContext:Model -> output: CVGenerationRequest:Model && SensitiveInformationMap:Model
4. AI CV & Cover Letter Generation
    Generate tailored documents using the job description and selected portfolio information.
    -> Input :CVGenerationRequest:Model && suggestedFixes?(from next step) -> output: CVPreview:JSON && CoverletterPreview:JSON
5. AI Quality Assurance- recruiter/ATS reviewer
    Evaluate factual accuracy, job relevance, completeness, consistency, and writing quality.
    -> Input: CVPreview:JSON && CoverletterPreview:JSON && JdText -> output: suggestedFixes?:String && score:int(0-100)
    -> if score < 70 , call back AI CV & Cover Letter Generation and give suggestedFixes.
6. Sensitive Information Restoration
    Replace placeholders with verified personal information.
    -> Input: CVPreview:JSON && CoverletterPreview:JSON && SensitiveInformationMap:Model -> output: CVFinal:JSON && CoverletterFinal:JSON
7. User Review & Approval
    Allow users to review, edit, and approve both documents.
    -> Input: CVFinal:JSON && CoverletterFinal:JSON -> output: CVEdited:JSON && CoverletterEdited:JSON 
8. Document Generation & Export
    Generate final CV and cover letter files in PDF and/or DOCX format.
    -> Input: CVEdited:JSON && CoverletterEdited:JSON  && CVFrame:LaTex && CoverletterFrame:Latext -> output: CV:PDF && Coverletter:PDF

</details>

<details>
<summary><strong>Problem 2: Choose web crawling technologies</strong></summary>

### Problem
I choose Firecrawl because it help me Extracting clean content from one URL, but it cost money after 1,000 pages per month. This introduces a potential financial risk if the application receives an unusually high volume of requests (DoS attack).

### Proposed Solution
Building my own crawler using HttpClient + HtmlAgilityPack.

</details>

<details>
<summary><strong>Problem 3: .NET services for job application is too complex</strong></summary>

### Problem
8 steps in CV & Cover Letter Generation Pipeline is too long for a single service. It really hard to find an issue while implementing

### Proposed Solution
Create services with Single Responsibility (independently) to make it easier for testing later

</details>