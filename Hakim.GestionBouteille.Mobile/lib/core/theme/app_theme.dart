import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:google_fonts/google_fonts.dart';
import '../constants/app_colors.dart';
import '../constants/app_spacing.dart';

class AppTheme {
  AppTheme._();

  // ── Shared helpers ────────────────────────────────────────────────────────

  static TextTheme _textTheme(Brightness brightness) {
    final base = brightness == Brightness.light
        ? ThemeData.light().textTheme
        : ThemeData.dark().textTheme;
    return GoogleFonts.interTextTheme(base);
  }

  static OutlineInputBorder _inputBorder(Color borderColor, {double width = 1}) =>
      OutlineInputBorder(
        borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
        borderSide: BorderSide(color: borderColor, width: width),
      );

  // ── Light theme ───────────────────────────────────────────────────────────

  static ThemeData get lightTheme {
    const c = AppColors.light;
    return _build(
      brightness:  Brightness.light,
      colors:      c,
      systemUi:    SystemUiOverlayStyle.dark,
    );
  }

  // ── Dark theme ────────────────────────────────────────────────────────────

  static ThemeData get darkTheme {
    const c = AppColors.dark;
    return _build(
      brightness: Brightness.dark,
      colors:     c,
      systemUi:   SystemUiOverlayStyle.light,
    );
  }

  // ── Common builder ────────────────────────────────────────────────────────

  static ThemeData _build({
    required Brightness brightness,
    required AppColors  colors,
    required SystemUiOverlayStyle systemUi,
  }) {
    final tt = _textTheme(brightness);

    return ThemeData(
      useMaterial3:            true,
      brightness:              brightness,
      extensions:              [colors],
      scaffoldBackgroundColor: colors.background,
      cardColor:               colors.surface,
      dividerColor:            colors.border,

      colorScheme: ColorScheme(
        brightness:      brightness,
        primary:         colors.primary,
        onPrimary:       Colors.white,
        primaryContainer:colors.primary.withOpacity(0.12),
        onPrimaryContainer: colors.primary,
        secondary:       colors.secondary,
        onSecondary:     Colors.white,
        secondaryContainer: colors.secondary.withOpacity(0.12),
        onSecondaryContainer: colors.secondary,
        surface:         colors.surface,
        onSurface:       colors.textPrimary,
        surfaceContainerHighest: colors.surfaceElevated,
        error:           colors.error,
        onError:         Colors.white,
        outline:         colors.border,
        outlineVariant:  colors.border,
        shadow:          Colors.transparent,
        scrim:           Colors.black54,
        inverseSurface:  brightness == Brightness.light
            ? AppColors.dark.surface : AppColors.light.surface,
        onInverseSurface: brightness == Brightness.light
            ? AppColors.dark.textPrimary : AppColors.light.textPrimary,
        inversePrimary:  colors.primary,
      ),

      textTheme: tt,
      primaryTextTheme: tt,

      // ── AppBar ────────────────────────────────────────────────────────────
      appBarTheme: AppBarTheme(
        backgroundColor:  colors.surface,
        foregroundColor:  colors.textPrimary,
        elevation:        0,
        scrolledUnderElevation: 0,
        centerTitle:      false,
        surfaceTintColor: Colors.transparent,
        systemOverlayStyle: systemUi.copyWith(
          statusBarColor: Colors.transparent,
        ),
        titleTextStyle: GoogleFonts.inter(
          fontSize:   18,
          fontWeight: FontWeight.w600,
          color:      colors.textPrimary,
        ),
        iconTheme: IconThemeData(color: colors.textPrimary),
        actionsIconTheme: IconThemeData(color: colors.textPrimary),
      ),

      // ── Card ──────────────────────────────────────────────────────────────
      cardTheme: CardTheme(
        color:     colors.surface,
        elevation: 0,
        margin:    EdgeInsets.zero,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
          side: BorderSide(color: colors.border, width: 0.5),
        ),
      ),

      // ── Bottom navigation ─────────────────────────────────────────────────
      navigationBarTheme: NavigationBarThemeData(
        backgroundColor:       colors.surface,
        indicatorColor:        colors.primary.withOpacity(0.12),
        surfaceTintColor:      Colors.transparent,
        elevation:             0,
        shadowColor:           Colors.transparent,
        labelTextStyle: WidgetStateProperty.resolveWith((states) {
          final selected = states.contains(WidgetState.selected);
          return GoogleFonts.inter(
            fontSize:   11,
            fontWeight: selected ? FontWeight.w600 : FontWeight.w400,
            color: selected ? colors.primary : colors.textSecondary,
          );
        }),
        iconTheme: WidgetStateProperty.resolveWith((states) {
          final selected = states.contains(WidgetState.selected);
          return IconThemeData(
            color: selected ? colors.primary : colors.textSecondary,
            size:  22,
          );
        }),
      ),

      // ── Input ─────────────────────────────────────────────────────────────
      inputDecorationTheme: InputDecorationTheme(
        filled:           true,
        fillColor:        colors.surface,   // white — visible on any background
        border:           _inputBorder(colors.border),
        enabledBorder:    _inputBorder(colors.border),
        focusedBorder:    _inputBorder(colors.primary, width: 1.5),
        errorBorder:      _inputBorder(colors.error),
        focusedErrorBorder: _inputBorder(colors.error, width: 1.5),
        hintStyle: GoogleFonts.inter(
            fontSize: 14, color: colors.textSecondary),
        labelStyle: GoogleFonts.inter(
            fontSize: 14, color: colors.textSecondary),
        contentPadding: const EdgeInsets.symmetric(
          horizontal: AppSpacing.md,
          vertical:   AppSpacing.sm + 4,
        ),
      ),

      // ── Elevated button ───────────────────────────────────────────────────
      elevatedButtonTheme: ElevatedButtonThemeData(
        style: ElevatedButton.styleFrom(
          backgroundColor: colors.primary,
          foregroundColor: Colors.white,
          elevation:       0,
          padding: const EdgeInsets.symmetric(
              horizontal: AppSpacing.lg, vertical: AppSpacing.sm + 4),
          shape: RoundedRectangleBorder(
              borderRadius: BorderRadius.circular(AppSpacing.radiusMd)),
          textStyle: GoogleFonts.inter(
              fontSize: 14, fontWeight: FontWeight.w600),
        ),
      ),

      // ── Outlined button ───────────────────────────────────────────────────
      outlinedButtonTheme: OutlinedButtonThemeData(
        style: OutlinedButton.styleFrom(
          foregroundColor: colors.primary,
          side:            BorderSide(color: colors.border),
          padding: const EdgeInsets.symmetric(
              horizontal: AppSpacing.lg, vertical: AppSpacing.sm + 4),
          shape: RoundedRectangleBorder(
              borderRadius: BorderRadius.circular(AppSpacing.radiusMd)),
          textStyle: GoogleFonts.inter(
              fontSize: 14, fontWeight: FontWeight.w500),
        ),
      ),

      // ── Text button ───────────────────────────────────────────────────────
      textButtonTheme: TextButtonThemeData(
        style: TextButton.styleFrom(
          foregroundColor: colors.primary,
          textStyle: GoogleFonts.inter(
              fontSize: 14, fontWeight: FontWeight.w500),
        ),
      ),

      // ── Chip ─────────────────────────────────────────────────────────────
      chipTheme: ChipThemeData(
        backgroundColor:   colors.surfaceElevated,
        selectedColor:     colors.primary.withOpacity(0.12),
        labelStyle:        GoogleFonts.inter(fontSize: 12),
        side:              BorderSide(color: colors.border),
        shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(20)),
        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 0),
      ),

      // ── Divider ───────────────────────────────────────────────────────────
      dividerTheme: DividerThemeData(
        color:     colors.border,
        thickness: 0.5,
        space:     0,
      ),

      // ── Tab bar ───────────────────────────────────────────────────────────
      tabBarTheme: TabBarTheme(
        labelColor:        colors.primary,
        unselectedLabelColor: colors.textSecondary,
        indicatorColor:    colors.primary,
        dividerColor:      colors.border,
        labelStyle:    GoogleFonts.inter(
            fontSize: 13, fontWeight: FontWeight.w600),
        unselectedLabelStyle: GoogleFonts.inter(
            fontSize: 13, fontWeight: FontWeight.w400),
      ),

      // ── Dialog ───────────────────────────────────────────────────────────
      dialogTheme: DialogTheme(
        backgroundColor: colors.surface,
        elevation:       0,
        shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(AppSpacing.radiusLg)),
      ),

      // ── Popup menu ────────────────────────────────────────────────────────
      popupMenuTheme: PopupMenuThemeData(
        color:       colors.surface,
        elevation:   0,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
          side: BorderSide(color: colors.border, width: 0.5),
        ),
      ),
    );
  }

  // ── Legacy getters (used by main.dart before provider) ───────────────────
  static ThemeData get light => lightTheme;
  static ThemeData get dark  => darkTheme;
}
