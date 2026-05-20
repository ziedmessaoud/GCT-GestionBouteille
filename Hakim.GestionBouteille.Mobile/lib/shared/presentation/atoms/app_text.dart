import 'package:flutter/material.dart';
import '../../../core/constants/app_colors.dart';
import '../../../core/constants/app_typography.dart';

enum TextVariant { display, headline, title, body, label, caption }

class AppText extends StatelessWidget {
  final String      text;
  final TextVariant variant;
  final Color?      color;
  final TextAlign?  align;
  final int?        maxLines;
  final bool        overflow;

  const AppText(
    this.text, {
    super.key,
    this.variant  = TextVariant.body,
    this.color,
    this.align,
    this.maxLines,
    this.overflow = false,
  });

  TextStyle _style(BuildContext context) {
    final base = Theme.of(context).textTheme;
    final c    = AppColors.of(context);
    return switch (variant) {
      TextVariant.display  => base.displaySmall!.copyWith(
          fontSize: AppTypography.displaySize, fontWeight: AppTypography.bold),
      TextVariant.headline => base.headlineMedium!.copyWith(
          fontSize: AppTypography.headlineSize, fontWeight: AppTypography.bold),
      TextVariant.title    => base.titleMedium!.copyWith(
          fontSize: AppTypography.titleSize, fontWeight: AppTypography.semiBold),
      TextVariant.body     => base.bodyMedium!.copyWith(
          fontSize: AppTypography.bodySize, fontWeight: AppTypography.regular),
      TextVariant.label    => base.labelMedium!.copyWith(
          fontSize:   AppTypography.labelSize,
          fontWeight: AppTypography.medium,
          color:      color ?? c.textSecondary),
      TextVariant.caption  => base.bodySmall!.copyWith(
          fontSize:   AppTypography.captionSize,
          fontWeight: AppTypography.regular,
          color:      color ?? c.textSecondary),
    };
  }

  @override
  Widget build(BuildContext context) {
    return Text(
      text,
      style:     _style(context).copyWith(color: color),
      textAlign: align,
      maxLines:  maxLines,
      overflow:  overflow ? TextOverflow.ellipsis : null,
    );
  }
}
