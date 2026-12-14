import AppKit

// Preserve the selected altar illustration. This only crops transparent padding,
// scales it to the game's draw area, and rotates it for the building facings.
let root = URL(fileURLWithPath: FileManager.default.currentDirectoryPath)
let sourceURL = root.appendingPathComponent("Art/Concepts/Goleum_style_direction_v1.png")
let source = NSBitmapImageRep(data: try Data(contentsOf: sourceURL))!
let crop = source.cgImage!.cropping(to: CGRect(x: 1502, y: 186, width: 640, height: 408))!
let illustration = NSImage(cgImage: crop, size: NSSize(width: 640, height: 408))
let outputFolder = root.appendingPathComponent("Textures/Goleum/Altar")
try FileManager.default.createDirectory(at: outputFolder, withIntermediateDirectories: true)

let southWidth = 448
let southHeight = 288
let maxContentWidth: CGFloat = 408
let maxContentHeight: CGFloat = 268
let scale = min(maxContentWidth / illustration.size.width,
                maxContentHeight / illustration.size.height)
let contentWidth = illustration.size.width * scale
let contentHeight = illustration.size.height * scale
let placement = NSRect(x: (CGFloat(southWidth) - contentWidth) / 2,
                       y: (CGFloat(southHeight) - contentHeight) / 2,
                       width: contentWidth, height: contentHeight)

func render(_ facing: String, width: Int, height: Int, rotation: CGFloat) throws {
    let bitmap = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: width,
                                  pixelsHigh: height, bitsPerSample: 8,
                                  samplesPerPixel: 4, hasAlpha: true, isPlanar: false,
                                  colorSpaceName: .deviceRGB, bytesPerRow: 0,
                                  bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState()
    let context = NSGraphicsContext(bitmapImageRep: bitmap)!
    NSGraphicsContext.current = context
    let cg = context.cgContext
    if rotation == 180 {
        cg.translateBy(x: CGFloat(width), y: CGFloat(height))
        cg.rotate(by: .pi)
    } else if rotation == 90 {
        cg.translateBy(x: CGFloat(width), y: 0)
        cg.rotate(by: .pi / 2)
    } else if rotation == -90 {
        cg.translateBy(x: 0, y: CGFloat(height))
        cg.rotate(by: -.pi / 2)
    }
    illustration.draw(in: placement)
    NSGraphicsContext.restoreGraphicsState()
    let destination = outputFolder.appendingPathComponent("Altar_\(facing).png")
    try bitmap.representation(using: .png, properties: [:])!.write(to: destination)
}

// The default north-facing altar has its interaction cell to the south, so
// its steps belong at the bottom of the screen and the timber posts at the top.
try render("north", width: 448, height: 288, rotation: 0)
try render("south", width: 448, height: 288, rotation: 180)
try render("east", width: 288, height: 448, rotation: -90)
try render("west", width: 288, height: 448, rotation: 90)
