# Inventory Management System

A robust **.NET 10.0** & **Blazor WebAssembly** system for comprehensive inventory tracking, featuring variant management and real-time stock auditing.

## 🛠️ Technology Stack

| Layer | Technologies |
| :--- | :--- |
| **Framework** | .NET 10.0 |
| **Frontend** | Blazor WebAssembly |
| **UI Library** | **MudBlazor** (Material Design) |
| **API Client** | **Refit** (Typed REST Clients) |
| **Backend** | ASP.NET Core Minimal API |
| **ORM** | Entity Framework Core |
| **Database** | SQL Server |
| **Logging** | Serilog (Console & File) |
| **Security** | JWT Bearer Auth |

---

## 🚀 Quick Setup

1.  **Database**: Run `SQL/CreateTables.sql` and `SQL/SeedAdmin.sql` in your SQL Server.
2.  **Config**: Update `DefaultConnection` in `InventoryManagement.API/appsettings.json`.
3.  **Run**: Set both **API** and **Web** as startup projects and press **F5**.

**Login Credentials:**
- **Username**: `admin`
- **Password**: `admin123`

---

## 🔄 Application Flow

### 1. Product Master (Management)
The system supports two types of products:

-   **Simple Products**:
    -   Enter basic details (Code, Name, HSN).
    -   Since no variants exist, you can enter the **Default Cost Price** and **Default Selling Price** directly in the basic information section.
-   **Variant Products**:
    -   Click **"Add Variant"** to define attributes like Size (S, M, L) or Color (Red, Blue).
    -   The system automatically generates all possible **SKU Combinations**.
    -   In the generated table, you can set specific **Purchase Rates** and **Selling Prices** for each unique combination.

### 2. Inventory & Stock Flow
-   **Purchase**: Adding a Purchase record increases stock for specific product combinations.
-   **Sales (Invoicing)**: Creating an Invoice automatically deducts stock and validates availability.
-   **Stock Ledger**: Every movement is logged in the `StockTransactions` table for a complete audit trail.

### 3. System Setup & Configuration
-   **Access**: Click on the **Profile Icon** (top right) and select **"Setup"**.
-   **Document Numbering**: In this section, you can configure the auto-numbering logic for Invoices and Purchases.
-   **Customization**: Update the **Prefix**, **Separator**, **Suffix**, and **Padding** for each document type. The **Current Number** will automatically increment with each new transaction.

---

## 🗄️ Database Schema

| Table Name | Description |
| :--- | :--- |
| **Users** | Stores application users, roles, and plain-text passwords. |
| **Products** | Main registry for products (Code, Name, HSN, Active status). |
| **ProductVariants** | Defines variant types for a product (e.g., "Color", "Size"). |
| **ProductVariantOptions** | Stores specific choices for variants (e.g., "Red", "Large"). |
| **ProductCombinationProductVariantOption** | Join table mapping specific combinations to their selected variant options. |
| **ProductCombinations** | The core "Stock-Keeping" table. Stores unique SKUs, Prices, and Current Stock. |
| **Purchases** | Header information for supplier purchase orders. |
| **PurchaseDetails** | Line items for each purchase, linked to specific product combinations. |
| **Invoices** | Header information for customer sales/invoices. |
| **InvoiceDetails** | Line items for each sale, linked to specific product combinations. |
| **StockTransactions** | The ultimate ledger. Every stock change (Purchase/Sale) is recorded here. |
| **DocumentNumbering** | Manages auto-incrementing prefixes and suffixes for invoices/purchases. |

---

