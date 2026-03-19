# Qualitative KPI Sample Application

This is a Blazor sample application that demonstrates how to implement rich, qualitative KPI cards with inline editing capabilities, similar to magazine-style layouts.

## Features

### 🎨 Rich Content Editing
- **Multiple Content Types**: Text, Headings, Images, Quotes, and Dividers
- **In-Place Editing**: Click on any content block to edit directly
- **Rich Formatting**: Bold, italic, text alignment, colors, and font sizes
- **Visual Editor**: WYSIWYG-style editing experience

### 📱 Flexible Layouts
- **Single Column**: Traditional top-to-bottom layout
- **Two Column**: Magazine-style columns
- **Magazine Style**: Grid-based flexible layout
- **Image First**: Image-focused layout
- **Text First**: Text-focused layout

### 🎯 Content Block Types

1. **Text Blocks**
   - Multi-line text with formatting
   - Alignment options (left, center, right, justify)
   - Bold and italic styling

2. **Heading Blocks**
   - H1, H2, H3, H4 heading levels
   - Custom styling and alignment

3. **Image Blocks**
   - URL-based image insertion
   - Multiple alignment options (left, right, center, full width)
   - Width percentage control (25%, 50%, 75%, 100%)
   - Optional captions

4. **Quote Blocks**
   - Stylized blockquotes
   - Custom formatting and alignment

5. **Divider Blocks**
   - Visual separators between content sections

## How to Use

### Getting Started
1. **Run the application**: `dotnet run`
2. **Open your browser**: Navigate to `http://localhost:5167`
3. **Start editing**: Click the "Edit" button on any KPI card

### Editing Content
1. **Toggle Edit Mode**: Click the "Edit" button in the card header
2. **Add Content**: Click "Add Block" to create new content blocks
3. **Edit Content**: Click on any content block to start editing
4. **Format Content**: Use the formatting controls that appear during editing
5. **Save Changes**: Click the checkmark button to save your edits
6. **Change Layouts**: Use the layout dropdown when in edit mode

### Content Block Controls
When editing a block, you'll see:
- **Content Type Selector**: Choose between Text, Heading, Quote, Image
- **Formatting Options**: Bold, italic, alignment
- **Block-specific Options**: Heading levels, image alignment, etc.
- **Action Buttons**: Save (✓), Cancel (✗), Delete (🗑️)

### Sample Content
Click "Add Sample Content" to see an example of rich content formatting similar to corporate annual reports.

## Project Structure

```
QualitativeKpiSample/
├── Models/
│   ├── ContentBlock.cs          # Content block data model
│   └── QualitativeKpi.cs        # Main KPI data model
├── Components/
│   ├── ContentBlockEditor.razor # Individual block editor
│   └── QualitativeKpiCard.razor # Main KPI card component
└── wwwroot/
    └── css/
        └── qualitative-card.css # Custom styling
```

## Key Components

### `ContentBlock.cs`
Defines the data structure for individual content blocks with:
- Content type (Text, Heading, Image, Quote, Divider)
- Styling options (alignment, formatting, colors)
- Order for display sequence

### `ContentBlockEditor.razor`
The core editing component that provides:
- Inline editing functionality
- Content type switching
- Formatting controls
- Hover interactions

### `QualitativeKpiCard.razor`
The main card component that manages:
- Edit mode toggling
- Layout selection
- Content block coordination
- Sample content generation

## Technologies Used

- **Blazor Server** (.NET 8.0)
- **Bootstrap 5** for base styling
- **Bootstrap Icons** for UI icons
- **CSS Grid/Flexbox** for responsive layouts
- **CSS Custom Properties** for theming

## Responsive Design

The application is fully responsive and works on:
- Desktop computers
- Tablets
- Mobile phones

Layout automatically adapts to smaller screens by:
- Converting multi-column layouts to single column
- Adjusting image alignments
- Optimizing touch interactions

## Future Enhancements

Potential improvements for production use:
- Database persistence
- Real-time collaboration
- Image upload functionality
- Export to PDF/Word
- Template system
- Version history
- User permissions

## Running the Application

```bash
# Navigate to the project directory
cd QualitativeKpiSample

# Restore dependencies
dotnet restore

# Build the application
dotnet build

# Run the application
dotnet run
```

The application will be available at `http://localhost:5167`

## Integration with Existing KPI System

To integrate this into your existing MetricCard system:

1. **Extend DisplayType enum** to include `Qualitative = 5`
2. **Add qualitative detection** in MetricCard's initialization
3. **Implement data persistence** for content blocks
4. **Add API endpoints** for CRUD operations
5. **Update UI styling** to match your existing design system

This sample demonstrates the core functionality needed to implement rich, qualitative KPI cards with professional editing capabilities.