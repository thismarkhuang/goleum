import AppKit

// Pack the original Goleum redesign sheets into separate, aligned RimWorld
// body and head textures. The image designs come from the source PNGs above.
let root = URL(fileURLWithPath: FileManager.default.currentDirectoryPath)
let outputRoot = root.appendingPathComponent("Textures/Goleum")

func load(_ name: String) throws -> NSBitmapImageRep {
    let url = root.appendingPathComponent("Art/Source/\(name)")
    return NSBitmapImageRep(data: try Data(contentsOf: url))!
}

func bounds(in image: NSBitmapImageRep, xRange: Range<Int>, yRange: Range<Int>) -> CGRect {
    var minX = image.pixelsWide
    var minY = image.pixelsHigh
    var maxX = 0
    var maxY = 0
    for y in yRange {
        for x in xRange where image.colorAt(x: x, y: y)!.alphaComponent > 0.5 {
            minX = min(minX, x)
            minY = min(minY, y)
            maxX = max(maxX, x)
            maxY = max(maxY, y)
        }
    }
    precondition(minX <= maxX && minY <= maxY, "Missing artwork in sprite cell")
    let padding = 6
    return CGRect(x: max(xRange.lowerBound, minX - padding),
                  y: max(yRange.lowerBound, minY - padding),
                  width: min(xRange.upperBound - 1, maxX + padding) - max(xRange.lowerBound, minX - padding) + 1,
                  height: min(yRange.upperBound - 1, maxY + padding) - max(yRange.lowerBound, minY - padding) + 1)
}

func render(_ image: NSBitmapImageRep, from region: CGRect, to path: URL,
            height: CGFloat, top: CGFloat, xShift: CGFloat, mirror: Bool) throws {
    let cropped = image.cgImage!.cropping(to: region)!
    let part = NSImage(cgImage: cropped, size: region.size)
    let drawWidth = region.width / region.height * height
    let drawRect = NSRect(x: 64 - drawWidth / 2 + xShift,
                          y: 128 - top - height,
                          width: drawWidth, height: height)
    let bitmap = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: 128,
                                  pixelsHigh: 128, bitsPerSample: 8,
                                  samplesPerPixel: 4, hasAlpha: true, isPlanar: false,
                                  colorSpaceName: .deviceRGB, bytesPerRow: 0,
                                  bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState()
    let context = NSGraphicsContext(bitmapImageRep: bitmap)!
    context.imageInterpolation = .high
    NSGraphicsContext.current = context
    if mirror {
        context.cgContext.translateBy(x: 128, y: 0)
        context.cgContext.scaleBy(x: -1, y: 1)
    }
    part.draw(in: drawRect)
    NSGraphicsContext.restoreGraphicsState()
    try FileManager.default.createDirectory(at: path.deletingLastPathComponent(),
                                            withIntermediateDirectories: true)
    try bitmap.representation(using: .png, properties: [:])!.write(to: path)
}

struct ClassArt {
    let name: String
    let bodySheet: NSBitmapImageRep
    let headSheet: NSBitmapImageRep
    let bodyHeight: CGFloat
    let bodyTop: CGFloat
    let headHeight: CGFloat
    let headTop: CGFloat
}

let workerSheet = try load("Working_hulk_parts.png")
let soldierBodySheet = try load("Soldier_hulk_body_parts.png")
let soldierHeadSheet = try load("Soldier_hulk_heads.png")
let classes = [
    ClassArt(name: "Working", bodySheet: workerSheet, headSheet: workerSheet,
             bodyHeight: 73, bodyTop: 40, headHeight: 42, headTop: 17),
    ClassArt(name: "Soldier", bodySheet: soldierBodySheet, headSheet: soldierHeadSheet,
             bodyHeight: 78, bodyTop: 34, headHeight: 45, headTop: 15),
]

for art in classes {
    for (column, facing) in ["south", "east", "north"].enumerated() {
        let bodyX = (column * 512)..<((column + 1) * 512)
        let bodyRegion = bounds(in: art.bodySheet, xRange: bodyX, yRange: 480..<960)
        let headX = (column * art.headSheet.pixelsWide / 3)..<((column + 1) * art.headSheet.pixelsWide / 3)
        let headY = art.name == "Working" ? 0..<450 : 0..<art.headSheet.pixelsHigh
        let headRegion = bounds(in: art.headSheet, xRange: headX, yRange: headY)
        let bodyShift: CGFloat = facing == "east" ? 3 : 0
        let headShift: CGFloat = facing == "east" ? 8 : 0
        let folder = outputRoot.appendingPathComponent(art.name)
        try render(art.bodySheet, from: bodyRegion,
                   to: folder.appendingPathComponent("Body_\(facing).png"),
                   height: art.bodyHeight, top: art.bodyTop, xShift: bodyShift, mirror: false)
        try render(art.headSheet, from: headRegion,
                   to: folder.appendingPathComponent("Head_\(facing).png"),
                   height: art.headHeight, top: art.headTop, xShift: headShift, mirror: false)
        if facing == "east" {
            try render(art.bodySheet, from: bodyRegion,
                       to: folder.appendingPathComponent("Body_west.png"),
                       height: art.bodyHeight, top: art.bodyTop, xShift: bodyShift, mirror: true)
            try render(art.headSheet, from: headRegion,
                       to: folder.appendingPathComponent("Head_west.png"),
                       height: art.headHeight, top: art.headTop, xShift: headShift, mirror: true)
        }
    }
}

let previewFolder = root.appendingPathComponent("Art/Previews")
try FileManager.default.createDirectory(at: previewFolder, withIntermediateDirectories: true)
for art in classes {
    for facing in ["south", "east", "north", "west"] {
        let bitmap = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: 128,
                                      pixelsHigh: 128, bitsPerSample: 8,
                                      samplesPerPixel: 4, hasAlpha: true, isPlanar: false,
                                      colorSpaceName: .deviceRGB, bytesPerRow: 0,
                                      bitsPerPixel: 0)!
        NSGraphicsContext.saveGraphicsState()
        NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: bitmap)
        for part in ["Body", "Head"] {
            let url = outputRoot.appendingPathComponent("\(art.name)/\(part)_\(facing).png")
            NSImage(contentsOf: url)!.draw(in: NSRect(x: 0, y: 0, width: 128, height: 128))
        }
        NSGraphicsContext.restoreGraphicsState()
        let url = previewFolder.appendingPathComponent("\(art.name)_\(facing).png")
        try bitmap.representation(using: .png, properties: [:])!.write(to: url)
    }
}
