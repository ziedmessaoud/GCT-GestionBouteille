import 'package:flutter/material.dart';
import '../../../core/constants/app_colors.dart';
import '../../../core/constants/app_spacing.dart';

class AppDivider extends StatelessWidget {
  final double  height;
  final Color?  color;
  final double? indent;

  const AppDivider({super.key, this.height = 1, this.color, this.indent});

  @override
  Widget build(BuildContext context) {
    return Divider(
      height:    height + AppSpacing.sm * 2,
      thickness: height,
      color:     color ?? AppColors.of(context).border,
      indent:    indent,
      endIndent: indent,
    );
  }
}
