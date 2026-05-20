import 'package:flutter/material.dart';
import '../../../core/constants/app_colors.dart';

enum AppButtonVariant { primary, secondary, danger, ghost }

class AppButton extends StatelessWidget {
  final String           label;
  final VoidCallback?    onPressed;
  final AppButtonVariant variant;
  final bool             isLoading;
  final bool             fullWidth;
  final IconData?        leadingIcon;
  final double?          height;

  const AppButton({
    super.key,
    required this.label,
    this.onPressed,
    this.variant    = AppButtonVariant.primary,
    this.isLoading  = false,
    this.fullWidth  = false,
    this.leadingIcon,
    this.height,
  });

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);

    final content = isLoading
        ? const SizedBox(
            width: 20, height: 20,
            child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
          )
        : Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              if (leadingIcon != null) ...[
                Icon(leadingIcon, size: 18),
                const SizedBox(width: 6),
              ],
              Text(label),
            ],
          );

    Widget button = switch (variant) {
      AppButtonVariant.primary   => ElevatedButton(
          onPressed: isLoading ? null : onPressed,
          child: content,
        ),
      AppButtonVariant.secondary => OutlinedButton(
          onPressed: isLoading ? null : onPressed,
          child: content,
        ),
      AppButtonVariant.danger    => ElevatedButton(
          style: ElevatedButton.styleFrom(
            backgroundColor: c.error,
            foregroundColor: Colors.white,
            elevation: 0,
          ),
          onPressed: isLoading ? null : onPressed,
          child: content,
        ),
      AppButtonVariant.ghost     => TextButton(
          onPressed: isLoading ? null : onPressed,
          child: content,
        ),
    };

    if (height != null) button = SizedBox(height: height, child: button);
    return fullWidth ? SizedBox(width: double.infinity, child: button) : button;
  }
}
