import AppKit

let root = URL(fileURLWithPath: FileManager.default.currentDirectoryPath)
let sourceURL = root.appendingPathComponent("Art/Source/StoneScepter_source.png")
let source = NSBitmapImageRep(data: try Data(contentsOf: sourceURL))!
var minX = source.pixelsWide
var minY = source.pixelsHigh
var maxX = 0
var maxY = 0
for y in 0..<source.pixelsHigh {
    for x in 0..<source.pixelsWide where source.colorAt(x: x, y: y)!.alphaComponent > 0.5 {
        minX = min(minX, x)
        minY = min(minY, y)
        maxX = max(maxX, x)
        maxY = max(maxY, y)
    }
}
precondition(minX <= maxX && minY <= maxY)
let pad = 8
let cropRect = CGRect(x: max(0, minX - pad), y: max(0, minY - pad),
                      width: min(source.pixelsWide - 1, maxX + pad) - max(0, minX - pad) + 1,
                      height: min(source.pixelsHigh - 1, maxY + pad) - max(0, minY - pad) + 1)
let cropped = source.cgImage!.cropping(to: cropRect)!
let weapon = NSImage(cgImage: cropped, size: cropRect.size)
let scale = min(96 / weapon.size.width, 38 / weapon.size.height)
let width = weapon.size.width * scale
let height = weapon.size.height * scale
let bitmap = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: 128,
                              pixelsHigh: 128, bitsPerSample: 8,
                              samplesPerPixel: 4, hasAlpha: true, isPlanar: false,
                              colorSpaceName: .deviceRGB, bytesPerRow: 0,
                              bitsPerPixel: 0)!
NSGraphicsContext.saveGraphicsState()
let context = NSGraphicsContext(bitmapImageRep: bitmap)!
context.imageInterpolation = .high
NSGraphicsContext.current = context
weapon.draw(in: NSRect(x: (128 - width) / 2, y: (128 - height) / 2,
                       width: width, height: height))
NSGraphicsContext.restoreGraphicsState()
let destination = root.appendingPathComponent("Textures/Goleum/Weapons/StoneScepter.png")
try FileManager.default.createDirectory(at: destination.deletingLastPathComponent(),
                                        withIntermediateDirectories: true)
try bitmap.representation(using: .png, properties: [:])!.write(to: destination)
