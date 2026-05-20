import 'package:flutter/material.dart';
import '../../../core/constants/app_colors.dart';

class AppIcon extends StatelessWidget {
  final IconData icon;
  final double   size;
  final Color?   color;
  final Color?   backgroundColor;
  final double   padding;

  const AppIcon(
    this.icon, {
    super.key,
    this.size            = 24,
    this.color,
    this.backgroundColor,
    this.padding         = 0,
  });

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    final iconWidget = Icon(
      icon,
      size:  size,
      color: color ?? c.textPrimary,
    );

    if (backgroundColor != null || padding > 0) {
      return Container(
        padding:    EdgeInsets.all(padding),
        decoration: backgroundColor != null
            ? BoxDecoration(
                color:        backgroundColor,
                borderRadius: BorderRadius.circular(8),
              )
            : null,
        child: iconWidget,
      );
    }
    return iconWidget;
  }
}
