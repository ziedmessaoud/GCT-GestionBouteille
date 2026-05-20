import 'package:flutter/material.dart';
import '../../../core/constants/app_colors.dart';
import '../../../core/constants/app_spacing.dart';

/// Two-zone auth layout:
///  - Top zone  : colored gradient with decorative circles, logo + title
///  - Bottom zone: rounded card panel with the form
class AuthTemplate extends StatelessWidget {
  final Widget  logo;
  final Widget  title;
  final Widget  formSlot;
  final Widget? footerSlot;

  const AuthTemplate({
    super.key,
    required this.logo,
    required this.title,
    required this.formSlot,
    this.footerSlot,
  });

  @override
  Widget build(BuildContext context) {
    final size = MediaQuery.of(context).size;
    final c    = AppColors.of(context);

    return Scaffold(
      backgroundColor: c.primary,
      body: Stack(
        children: [
          // ── Decorative circles on gradient ─────────────────────────────
          Positioned(
            top:   -70,
            right: -50,
            child: Container(
              width:  200,
              height: 200,
              decoration: BoxDecoration(
                shape: BoxShape.circle,
                color: Colors.white.withOpacity(0.06),
              ),
            ),
          ),
          Positioned(
            top:  60,
            left: -70,
            child: Container(
              width:  160,
              height: 160,
              decoration: BoxDecoration(
                shape: BoxShape.circle,
                color: Colors.white.withOpacity(0.05),
              ),
            ),
          ),
          Positioned(
            top:   size.height * 0.18,
            right: size.width * 0.12,
            child: Container(
              width:  48,
              height: 48,
              decoration: BoxDecoration(
                shape: BoxShape.circle,
                color: Colors.white.withOpacity(0.08),
              ),
            ),
          ),

          // ── Main column ────────────────────────────────────────────────
          SafeArea(
            child: Column(
              children: [
                // Top section — logo + title on gradient
                SizedBox(
                  height: size.height * 0.34,
                  child: Center(
                    child: Column(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        logo,
                        const SizedBox(height: AppSpacing.md),
                        title,
                      ],
                    ),
                  ),
                ),

                // Bottom section — white card panel
                Expanded(
                  child: Container(
                    width: double.infinity,
                    decoration: BoxDecoration(
                      color: c.background,
                      borderRadius: const BorderRadius.only(
                        topLeft:  Radius.circular(AppSpacing.radiusXl),
                        topRight: Radius.circular(AppSpacing.radiusXl),
                      ),
                    ),
                    child: SingleChildScrollView(
                      padding: const EdgeInsets.fromLTRB(
                        AppSpacing.xl,
                        AppSpacing.xl,
                        AppSpacing.xl,
                        AppSpacing.xl,
                      ),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.stretch,
                        children: [
                          formSlot,
                          if (footerSlot != null) ...[
                            const SizedBox(height: AppSpacing.lg),
                            footerSlot!,
                          ],
                          const SizedBox(height: AppSpacing.xl),
                        ],
                      ),
                    ),
                  ),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
