import Foundation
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

enum IconTestScope {
    /// GitHub Actions sets `GITHUB_ACTIONS=true`. Full-catalog arguments would still
    /// be discovered (and skipped) with `.disabled(if:)`, so the argument list itself
    /// shrinks in CI.
    static var isGitHubActions: Bool {
        ProcessInfo.processInfo.environment["GITHUB_ACTIONS"] == "true"
    }

    static let icons: [Icons] = {
        if isGitHubActions {
            return IconSample.all
        }
        return Array(Icons.allCases)
    }()
}
