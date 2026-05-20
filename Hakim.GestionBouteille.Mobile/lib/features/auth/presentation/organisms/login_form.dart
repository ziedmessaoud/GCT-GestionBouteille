import 'package:flutter/material.dart';
import '../../../../shared/presentation/atoms/app_button.dart';
import '../../../../shared/presentation/molecules/app_text_field.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';

class LoginForm extends StatefulWidget {
  final void Function(String username, String password) onSubmit;
  final bool    isLoading;
  final String? errorMessage;

  const LoginForm({
    super.key,
    required this.onSubmit,
    this.isLoading    = false,
    this.errorMessage,
  });

  @override
  State<LoginForm> createState() => _LoginFormState();
}

class _LoginFormState extends State<LoginForm> {
  final _usernameCtrl = TextEditingController();
  final _passwordCtrl = TextEditingController();
  String? _usernameError;
  String? _passwordError;

  void _submit() {
    setState(() {
      _usernameError = _usernameCtrl.text.trim().isEmpty ? 'Champ requis' : null;
      _passwordError = _passwordCtrl.text.isEmpty        ? 'Champ requis' : null;
    });
    if (_usernameError != null || _passwordError != null) return;
    widget.onSubmit(_usernameCtrl.text.trim(), _passwordCtrl.text);
  }

  @override
  void dispose() {
    _usernameCtrl.dispose();
    _passwordCtrl.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        // Section header
        Text(
          'Connexion',
          style: TextStyle(
            fontSize:      20,
            fontWeight:    FontWeight.w700,
            color:         c.textPrimary,
            letterSpacing: -0.3,
          ),
        ),
        const SizedBox(height: 4),
        Text(
          'Entrez vos identifiants pour accéder',
          style: TextStyle(fontSize: 13, color: c.textSecondary),
        ),
        const SizedBox(height: AppSpacing.lg),
        AppTextField(
          label:        'Identifiant',
          hint:         'Entrez votre identifiant',
          controller:   _usernameCtrl,
          errorText:    _usernameError,
          prefixIcon:   Icons.person_outline,
          keyboardType: TextInputType.text,
        ),
        const SizedBox(height: AppSpacing.md),
        AppTextField(
          label:       'Mot de passe',
          hint:        'Entrez votre mot de passe',
          controller:  _passwordCtrl,
          errorText:   _passwordError,
          obscureText: true,
          prefixIcon:  Icons.lock_outline,
        ),
        if (widget.errorMessage != null) ...[
          const SizedBox(height: AppSpacing.md),
          Container(
            padding: const EdgeInsets.all(AppSpacing.sm + 4),
            decoration: BoxDecoration(
              color:        c.error.withOpacity(0.08),
              borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
              border:       Border.all(color: c.error.withOpacity(0.3)),
            ),
            child: Row(
              children: [
                Icon(Icons.error_outline, color: c.error, size: 18),
                const SizedBox(width: AppSpacing.sm),
                Expanded(
                  child: Text(
                    widget.errorMessage!,
                    style: TextStyle(color: c.error, fontSize: 13),
                  ),
                ),
              ],
            ),
          ),
        ],
        const SizedBox(height: AppSpacing.lg),
        AppButton(
          label:       'Se connecter',
          onPressed:   _submit,
          isLoading:   widget.isLoading,
          fullWidth:   true,
          leadingIcon: Icons.login,
          height:      50,
        ),
      ],
    );
  }
}
