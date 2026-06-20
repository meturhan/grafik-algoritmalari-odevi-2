# Grafik Algoritmaları Ödevi 2 — Computer Graphics Homework 2

**Author:** M. Emre TURHAN (meturhan@hotmail.com)  
**Year:** ~2008–2009  
**Language:** C# (.NET 2.0)  
**Platform:** Windows Forms (WinForms)  
**Solution:** Visual Studio 2005/2008 Solution containing 4 independent sub-projects

## Overview

This is the second computer graphics homework project, containing four separate WinForms applications that demonstrate curves, convex hull computation, 2D transformations, and shadow rendering. Each sub-project is a standalone executable in a single Visual Studio solution.

## Sub-Projects

### 1. Bezier_1 — Bézier Curve Drawing

**Folder:** `Bezier_1/Bezier_1/`

An interactive application that draws a Bézier curve through user-placed control points. The user clicks on the `PictureBox` to place black pixels, which serve as control points. When the "Draw" button is clicked, the application:

1. Scans the image to find the first black pixel (start point) and last black pixel (end point)
2. Collects all intermediate black pixels as control points
3. Computes the Bézier curve using the Bernstein polynomial formulation with factorial-based binomial coefficients
4. Renders the resulting curve in green using `DrawCurve`

The algorithm uses a progress bar to visualize computation progress.

**Key concepts:**
- Cubic Bézier curves (generalized to n control points)
- Bernstein polynomials: B(t) = Σ Pᵢ · C(n,i) · tⁱ · (1-t)ⁿ⁻ⁱ
- Binomial coefficient computation via factorial function
- Point scanning and extraction from bitmap

### 2. Disbukey_1 — Convex Hull Computation

**Folder:** `Disbukey_1/Disbukey_1/`

An application that computes and displays the convex hull of a set of random points. The user specifies the number of points (via a numeric up-down control), clicks "Generate Points" to place random black pixels, then clicks "Draw Hull" to compute and outline the convex hull.

The convex hull algorithm works as follows:
1. Finds the rightmost pixel as the starting point
2. Uses a line-walking approach (Kontrolcu function) that follows the line-of-sight between points
3. Traces the hull boundary by scanning around the point set in four phases (leftward, downward, rightward, upward)
4. Draws hull edges in black between successive boundary points

**Key concepts:**
- Convex hull algorithms
- Point-in-set boundary detection
- Line-of-sight traversal between points
- Random point generation

### 3. Eksen_1 — Coordinate System & 2D Transformations

**Folder:** `Eksen_1/Eksen_1/`

An interactive drawing application focused on 2D coordinate transformations. The user can:
1. **Draw freely** by holding the mouse button and moving (freehand drawing in green)
2. **Set an axis line** by entering an X coordinate in the text box and clicking "Draw Axis" (draws a vertical black line)
3. **Apply reflection** by clicking "Reflect" — the freehand drawing is mirrored across the vertical axis
4. **Render a light-source effect** (kaynagiYerlestir) that draws concentric fading ellipses from a fixed point

**Key concepts:**
- 2D coordinate transformations (reflection/mirroring)
- Freehand drawing via mouse tracking (`MouseDown`, `MouseMove`, `MouseUp`)
- Symmetry computation: reflected_x = axisX + (axisX - original_x)
- Alpha-blended concentric rendering for visual effects

### 4. Golge_1 — Shadow Projection Rendering

**Folder:** `Golge_1/Golge_1/`

A shadow-rendering demonstration. The user clicks on the `PictureBox` to place a "light source" (red ellipse), and can configure:
- **Light power** (KaynakGucu): Number of light-emitting cycles
- **Light range** (KaynakUzunlugu): Distance between successive alpha layers

When the user clicks "Draw Objects", blue obstacles are placed (circles and rectangles). The light source then emits concentric rings outward with decreasing alpha (transparency) values, simulating a shadow/light gradient effect.

**Key concepts:**
- Shadow rendering and light simulation
- Alpha blending for gradient transparency
- Light source placement and intensity
- `Color.FromArgb(alpha, color)` for semi-transparent rendering
- `System.Drawing.Drawing2D` for graphics rendering

## Technical Details

- All sub-projects use `System.Drawing.Bitmap` and `System.Drawing.Graphics` for rendering
- Mouse events drive all user interaction
- Turkish UI labels and comments throughout each source file
- Each form has a clear/reset button to start over

## How to Build

Open `Bezier_1/Bezier_1.sln`, `Disbukey_1/Disbukey_1.sln`, `Eksen_1/Eksen_1.sln`, and `Golge_1/Golge_1.sln` separately in Visual Studio 2005/2008 or later. Build and run each project. Target framework: .NET 2.0.
