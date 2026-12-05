using TablerIcons;

namespace Enumerated.TablerIcons.Avalonia.Tests;

static class IconSample
{
    public static readonly Icons[] Paired =
    [
        Icons.IconTrashX,
        Icons.IconTrashXFilled,
        Icons.IconHeart,
        Icons.IconHeartFilled,
        Icons.IconStar,
        Icons.IconStarFilled,
        Icons.IconHome,
        Icons.IconHomeFilled,
        Icons.IconUser,
        Icons.IconUserFilled,
        Icons.IconBrandGithub,
        Icons.IconBrandGithubFilled,
    ];

    public static readonly Icons[] OutlineOnly =
    [
        Icons.IconAbacus,
        Icons.IconActivity,
        Icons.IconArrowNarrowUp,
        Icons.IconFocus2,
        Icons.IconPercentage20,
        Icons.IconBrandParsinta,
        Icons.IconAcorn,
        Icons.IconAbc,
    ];

    public static IEnumerable<Icons> All => Paired.Concat(OutlineOnly);
}
