import 'package:flutter/material.dart';
import '../atoms/app_text.dart';

class AppTextField extends StatefulWidget {
  final String                  label;
  final String?                 hint;
  final String?                 errorText;
  final TextEditingController?  controller;
  final bool                    obscureText;
  final TextInputType           keyboardType;
  final ValueChanged<String>?   onChanged;
  final IconData?               prefixIcon;
  final bool                    readOnly;
  final int?                    maxLines;
  final String?                 initialValue;

  const AppTextField({
    super.key,
    required this.label,
    this.hint,
    this.errorText,
    this.controller,
    this.obscureText   = false,
    this.keyboardType  = TextInputType.text,
    this.onChanged,
    this.prefixIcon,
    this.readOnly      = false,
    this.maxLines      = 1,
    this.initialValue,
  });

  @override
  State<AppTextField> createState() => _AppTextFieldState();
}

class _AppTextFieldState extends State<AppTextField> {
  late bool _obscured;

  @override
  void initState() {
    super.initState();
    _obscured = widget.obscureText;
  }

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      mainAxisSize: MainAxisSize.min,
      children: [
        AppText(widget.label, variant: TextVariant.label),
        const SizedBox(height: 6),
        TextField(
          controller:   widget.controller,
          obscureText:  _obscured,
          keyboardType: widget.keyboardType,
          readOnly:     widget.readOnly,
          maxLines:     widget.obscureText ? 1 : widget.maxLines,
          onChanged:    widget.onChanged,
          decoration: InputDecoration(
            hintText:   widget.hint,
            errorText:  widget.errorText,
            prefixIcon: widget.prefixIcon != null ? Icon(widget.prefixIcon) : null,
            suffixIcon: widget.obscureText
                ? IconButton(
                    icon: Icon(_obscured ? Icons.visibility_off_outlined : Icons.visibility_outlined),
                    onPressed: () => setState(() => _obscured = !_obscured),
                  )
                : null,
          ),
        ),
      ],
    );
  }
}
