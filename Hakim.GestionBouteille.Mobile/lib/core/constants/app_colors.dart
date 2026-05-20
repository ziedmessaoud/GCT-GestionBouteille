import 'package:flutter/material.dart';

/// Semantic color set for one brightness mode.
/// Register as a ThemeExtension so every widget reads from Theme.of(context).
@immutable
class AppColors extends ThemeExtension<AppColors> {
  // ── Surface & background ─────────────────────────────────────────────────
  final Color background;
  final Color surface;
  final Color surfaceElevated;
  final Color border;

  // ── Text ─────────────────────────────────────────────────────────────────
  final Color textPrimary;
  final Color textSecondary;

  // ── Accent (same in both modes) ───────────────────────────────────────────
  final Color primary;    // blue
  final Color secondary;  // teal
  final Color error;
  final Color success;
  final Color warning;
  final Color purple;

  // ── Badge pairs (bg + text, differs per mode) ─────────────────────────────
  final Color badgeBlueBg;
  final Color badgeBlueText;
  final Color badgeTealBg;
  final Color badgeTealText;
  final Color badgeAmberBg;
  final Color badgeAmberText;
  final Color badgeGreenBg;
  final Color badgeGreenText;
  final Color badgePurpleBg;
  final Color badgePurpleText;
  final Color badgeRedBg;
  final Color badgeRedText;

  const AppColors._({
    required this.background,
    required this.surface,
    required this.surfaceElevated,
    required this.border,
    required this.textPrimary,
    required this.textSecondary,
    required this.primary,
    required this.secondary,
    required this.error,
    required this.success,
    required this.warning,
    required this.purple,
    required this.badgeBlueBg,
    required this.badgeBlueText,
    required this.badgeTealBg,
    required this.badgeTealText,
    required this.badgeAmberBg,
    required this.badgeAmberText,
    required this.badgeGreenBg,
    required this.badgeGreenText,
    required this.badgePurpleBg,
    required this.badgePurpleText,
    required this.badgeRedBg,
    required this.badgeRedText,
  });

  // ── Static instances ──────────────────────────────────────────────────────

  static const AppColors light = AppColors._(
    background:      Color(0xFFEEF3FF),  // indigo-50 tint — branded, not generic grey
    surface:         Color(0xFFFFFFFF),
    surfaceElevated: Color(0xFFE6EDFC),
    border:          Color(0xFFD4DCF0),  // blue-grey tinted border
    textPrimary:     Color(0xFF0D1425),  // near-black with blue undertone
    textSecondary:   Color(0xFF64748B),  // slate-500
    primary:         Color(0xFF2563EB),  // blue-600 — richer, more distinctive
    secondary:       Color(0xFF0D9488),  // teal-600
    error:           Color(0xFFDC2626),  // red-600
    success:         Color(0xFF16A34A),  // green-600
    warning:         Color(0xFFD97706),  // amber-600
    purple:          Color(0xFF9333EA),  // purple-600
    badgeBlueBg:     Color(0x1A2563EB),
    badgeBlueText:   Color(0xFF1D4ED8),
    badgeTealBg:     Color(0x1A0D9488),
    badgeTealText:   Color(0xFF0F766E),
    badgeAmberBg:    Color(0x1AD97706),
    badgeAmberText:  Color(0xFF92400E),
    badgeGreenBg:    Color(0x1A16A34A),
    badgeGreenText:  Color(0xFF166534),
    badgePurpleBg:   Color(0x1A9333EA),
    badgePurpleText: Color(0xFF6B21A8),
    badgeRedBg:      Color(0x1ADC2626),
    badgeRedText:    Color(0xFF991B1B),
  );

  static const AppColors dark = AppColors._(
    background:      Color(0xFF080D1C),  // deep navy
    surface:         Color(0xFF0F1829),  // dark navy surface
    surfaceElevated: Color(0xFF172236),  // elevated dark navy
    border:          Color(0xFF1E2D47),  // navy-blue border
    textPrimary:     Color(0xFFEEF2FF),  // cool off-white
    textSecondary:   Color(0xFF7B8EA4),  // muted blue-grey
    primary:         Color(0xFF2563EB),
    secondary:       Color(0xFF0D9488),
    error:           Color(0xFFDC2626),
    success:         Color(0xFF16A34A),
    warning:         Color(0xFFD97706),
    purple:          Color(0xFF9333EA),
    badgeBlueBg:     Color(0x262563EB),  // 15%
    badgeBlueText:   Color(0xFF93C5FD),
    badgeTealBg:     Color(0x260D9488),
    badgeTealText:   Color(0xFF5EEAD4),
    badgeAmberBg:    Color(0x26D97706),
    badgeAmberText:  Color(0xFFFCD34D),
    badgeGreenBg:    Color(0x2616A34A),
    badgeGreenText:  Color(0xFF86EFAC),
    badgePurpleBg:   Color(0x269333EA),
    badgePurpleText: Color(0xFFD8B4FE),
    badgeRedBg:      Color(0x26DC2626),
    badgeRedText:    Color(0xFFFCA5A5),
  );

  // ── Context accessor ──────────────────────────────────────────────────────

  static AppColors of(BuildContext context) =>
      Theme.of(context).extension<AppColors>() ?? light;

  // ── Badge helpers ─────────────────────────────────────────────────────────

  Color badgeBgFor(Color accent) {
    if (accent == primary)   return badgeBlueBg;
    if (accent == secondary) return badgeTealBg;
    if (accent == warning)   return badgeAmberBg;
    if (accent == success)   return badgeGreenBg;
    if (accent == purple)    return badgePurpleBg;
    if (accent == error)     return badgeRedBg;
    return accent.withOpacity(0.12);
  }

  Color badgeTextFor(Color accent) {
    if (accent == primary)   return badgeBlueText;
    if (accent == secondary) return badgeTealText;
    if (accent == warning)   return badgeAmberText;
    if (accent == success)   return badgeGreenText;
    if (accent == purple)    return badgePurpleText;
    if (accent == error)     return badgeRedText;
    return accent;
  }

  // ── ThemeExtension overrides ──────────────────────────────────────────────

  @override
  AppColors copyWith({
    Color? background, Color? surface, Color? surfaceElevated, Color? border,
    Color? textPrimary, Color? textSecondary,
    Color? primary, Color? secondary, Color? error, Color? success,
    Color? warning, Color? purple,
    Color? badgeBlueBg, Color? badgeBlueText,
    Color? badgeTealBg, Color? badgeTealText,
    Color? badgeAmberBg, Color? badgeAmberText,
    Color? badgeGreenBg, Color? badgeGreenText,
    Color? badgePurpleBg, Color? badgePurpleText,
    Color? badgeRedBg, Color? badgeRedText,
  }) => AppColors._(
    background:      background      ?? this.background,
    surface:         surface         ?? this.surface,
    surfaceElevated: surfaceElevated ?? this.surfaceElevated,
    border:          border          ?? this.border,
    textPrimary:     textPrimary     ?? this.textPrimary,
    textSecondary:   textSecondary   ?? this.textSecondary,
    primary:         primary         ?? this.primary,
    secondary:       secondary       ?? this.secondary,
    error:           error           ?? this.error,
    success:         success         ?? this.success,
    warning:         warning         ?? this.warning,
    purple:          purple          ?? this.purple,
    badgeBlueBg:     badgeBlueBg     ?? this.badgeBlueBg,
    badgeBlueText:   badgeBlueText   ?? this.badgeBlueText,
    badgeTealBg:     badgeTealBg     ?? this.badgeTealBg,
    badgeTealText:   badgeTealText   ?? this.badgeTealText,
    badgeAmberBg:    badgeAmberBg    ?? this.badgeAmberBg,
    badgeAmberText:  badgeAmberText  ?? this.badgeAmberText,
    badgeGreenBg:    badgeGreenBg    ?? this.badgeGreenBg,
    badgeGreenText:  badgeGreenText  ?? this.badgeGreenText,
    badgePurpleBg:   badgePurpleBg   ?? this.badgePurpleBg,
    badgePurpleText: badgePurpleText ?? this.badgePurpleText,
    badgeRedBg:      badgeRedBg      ?? this.badgeRedBg,
    badgeRedText:    badgeRedText    ?? this.badgeRedText,
  );

  @override
  AppColors lerp(AppColors? other, double t) {
    if (other == null) return this;
    return AppColors._(
      background:      Color.lerp(background,      other.background,      t)!,
      surface:         Color.lerp(surface,         other.surface,         t)!,
      surfaceElevated: Color.lerp(surfaceElevated, other.surfaceElevated, t)!,
      border:          Color.lerp(border,          other.border,          t)!,
      textPrimary:     Color.lerp(textPrimary,     other.textPrimary,     t)!,
      textSecondary:   Color.lerp(textSecondary,   other.textSecondary,   t)!,
      primary:         Color.lerp(primary,         other.primary,         t)!,
      secondary:       Color.lerp(secondary,       other.secondary,       t)!,
      error:           Color.lerp(error,           other.error,           t)!,
      success:         Color.lerp(success,         other.success,         t)!,
      warning:         Color.lerp(warning,         other.warning,         t)!,
      purple:          Color.lerp(purple,          other.purple,          t)!,
      badgeBlueBg:     Color.lerp(badgeBlueBg,     other.badgeBlueBg,     t)!,
      badgeBlueText:   Color.lerp(badgeBlueText,   other.badgeBlueText,   t)!,
      badgeTealBg:     Color.lerp(badgeTealBg,     other.badgeTealBg,     t)!,
      badgeTealText:   Color.lerp(badgeTealText,   other.badgeTealText,   t)!,
      badgeAmberBg:    Color.lerp(badgeAmberBg,    other.badgeAmberBg,    t)!,
      badgeAmberText:  Color.lerp(badgeAmberText,  other.badgeAmberText,  t)!,
      badgeGreenBg:    Color.lerp(badgeGreenBg,    other.badgeGreenBg,    t)!,
      badgeGreenText:  Color.lerp(badgeGreenText,  other.badgeGreenText,  t)!,
      badgePurpleBg:   Color.lerp(badgePurpleBg,   other.badgePurpleBg,   t)!,
      badgePurpleText: Color.lerp(badgePurpleText, other.badgePurpleText, t)!,
      badgeRedBg:      Color.lerp(badgeRedBg,      other.badgeRedBg,      t)!,
      badgeRedText:    Color.lerp(badgeRedText,     other.badgeRedText,    t)!,
    );
  }
}
