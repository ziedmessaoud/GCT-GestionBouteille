import 'package:flutter/material.dart';
import 'app_colors.dart';

class AppTypography {
  AppTypography._();

  static const double displaySize  = 32.0;
  static const double headlineSize = 24.0;
  static const double titleSize    = 18.0;
  static const double bodySize     = 14.0;
  static const double labelSize    = 12.0;
  static const double captionSize  = 11.0;

  static const FontWeight regular  = FontWeight.w400;
  static const FontWeight medium   = FontWeight.w500;
  static const FontWeight semiBold = FontWeight.w600;
  static const FontWeight bold     = FontWeight.w700;
}

/// Context-aware text styles derived entirely from [Theme.of(context)].
class AppTextStyles {
  AppTextStyles._();

  /// Large bold number style used for KPI / stat values.
  static TextStyle statValue(BuildContext context) =>
      Theme.of(context).textTheme.headlineMedium!.copyWith(
        fontSize:   26,
        fontWeight: FontWeight.w700,
        color:      AppColors.of(context).textPrimary,
        height:     1.1,
        letterSpacing: -0.5,
      );

  /// Small muted label — mirrors [TextVariant.caption] in [AppText].
  static TextStyle caption(BuildContext context) =>
      Theme.of(context).textTheme.bodySmall!.copyWith(
        fontSize:   AppTypography.captionSize,
        fontWeight: AppTypography.regular,
        color:      AppColors.of(context).textSecondary,
      );
}
