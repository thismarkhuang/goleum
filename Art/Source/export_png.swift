import AppKit

let root = URL(fileURLWithPath: FileManager.default.currentDirectoryPath)

func render(_ source: String, _ target: String) throws {
    let sourceURL = root.appendingPathComponent("Art/Source/\(source).svg")
    let targetURL = root.appendingPathComponent("Textures/Goleum/\(target).png")
    let image = NSImage(contentsOf: sourceURL)!
    let width = Int(image.size.width)
    let height = Int(image.size.height)
    let bitmap = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: width, pixelsHigh: height,
                                  bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true,
                                  isPlanar: false, colorSpaceName: .deviceRGB,
                                  bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState()
    NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: bitmap)
    image.draw(in: NSRect(x: 0, y: 0, width: width, height: height))
    NSGraphicsContext.restoreGraphicsState()
    try FileManager.default.createDirectory(at: targetURL.deletingLastPathComponent(),
                                            withIntermediateDirectories: true)
    try bitmap.representation(using: .png, properties: [:])!.write(to: targetURL)
}

for kind in ["Working", "Soldier"] {
    for facing in ["south", "north", "east", "west"] {
        try render("\(kind)_Body_\(facing)", "\(kind)/Body_\(facing)")
    }
}
for facing in ["south", "north", "east", "west"] {
    try render("Altar_\(facing)", "Altar/Altar_\(facing)")
}
