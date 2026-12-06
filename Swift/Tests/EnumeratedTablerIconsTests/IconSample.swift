import EnumeratedTablerIcons

enum IconSample {
    static let paired: [Icons] = [
        .IconTrashX,
        .IconTrashXFilled,
        .IconHeart,
        .IconHeartFilled,
        .IconStar,
        .IconStarFilled,
        .IconHome,
        .IconHomeFilled,
        .IconUser,
        .IconUserFilled,
        .IconBrandGithub,
        .IconBrandGithubFilled,
    ]

    static let outlineOnly: [Icons] = [
        .IconAbacus,
        .IconActivity,
        .IconArrowNarrowUp,
        .IconFocus2,
        .IconPercentage20,
        .IconBrandParsinta,
        .IconAcorn,
        .IconAbc,
    ]

    static var all: [Icons] { paired + outlineOnly }

    static func hasCase(_ name: String) -> Bool {
        Icons.allCases.contains { String(describing: $0) == name }
    }
}
