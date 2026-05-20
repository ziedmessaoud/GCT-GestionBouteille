import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../shared/presentation/templates/auth_template.dart';
import '../organisms/login_form.dart';
import '../providers/auth_provider.dart';

class LoginPage extends ConsumerWidget {
  const LoginPage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final c         = AppColors.of(context);
    final authState = ref.watch(authProvider);

    ref.listen<AuthState>(authProvider, (_, next) {
      if (next is AuthAuthenticated) context.go('/dashboard');
    });

    final isLoading    = authState is AuthLoading;
    final errorMessage = authState is AuthError ? authState.message : null;

    return AuthTemplate(
      // Logo — HakimTechnologie logo on white card
      logo: Container(
        width:  88,
        height: 88,
        decoration: BoxDecoration(
          color:        Colors.white,
          borderRadius: BorderRadius.circular(AppSpacing.radiusXl),
          boxShadow: [
            BoxShadow(
              color:   Colors.black.withOpacity(0.12),
              blurRadius: 12,
              offset: const Offset(0, 4),
            ),
          ],
        ),
        padding: const EdgeInsets.all(10),
        child: Image.asset(
          'assets/images/hakim_logo.png',
          fit: BoxFit.contain,
        ),
      ),
      // Title — white text on gradient
      title: Column(
        children: [
          const AppText(
            'GCT Solution',
            variant: TextVariant.headline,
            color:   Colors.white,
          ),
          const SizedBox(height: 4),
          AppText(
            'Gestion des bouteilles de gaz',
            variant: TextVariant.caption,
            color:   Colors.white70,
          ),
        ],
      ),
      formSlot: LoginForm(
        isLoading:    isLoading,
        errorMessage: errorMessage,
        onSubmit:     (username, password) {
          ref.read(authProvider.notifier).login(username, password);
        },
      ),
      footerSlot: Center(
        child: AppText(
          'GCT © ${DateTime.now().year}',
          variant: TextVariant.caption,
          color:   c.textSecondary,
        ),
      ),
    );
  }
}
