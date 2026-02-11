name: Pull Request
description: Submit a pull request
title: "[PR]: "
body:
  - type: markdown
    attributes:
      value: |
        Thank you for contributing! Please fill out this template.
        
  - type: textarea
    id: description
    attributes:
      label: Description
      description: Describe your changes in detail
    validations:
      required: true
      
  - type: dropdown
    id: type
    attributes:
      label: Type of Change
      description: What type of change does your PR introduce?
      options:
        - Bug fix
        - New feature
        - Enhancement
        - Documentation update
        - Code refactoring
        - Performance improvement
        - Other
    validations:
      required: true
      
  - type: textarea
    id: motivation
    attributes:
      label: Motivation and Context
      description: Why is this change required? What problem does it solve?
    validations:
      required: true
      
  - type: textarea
    id: testing
    attributes:
      label: How Has This Been Tested?
      description: Describe how you tested your changes
    validations:
      required: true
      
  - type: checkboxes
    id: checklist
    attributes:
      label: Checklist
      description: Please check all that apply
      options:
        - label: My code follows the code style of this project
          required: true
        - label: I have tested my changes
          required: true
        - label: I have updated the documentation accordingly
          required: false
        - label: I have added tests to cover my changes
          required: false
        - label: All new and existing tests passed
          required: true
        - label: I have updated the CHANGELOG.md
          required: false
          
  - type: textarea
    id: screenshots
    attributes:
      label: Screenshots (if applicable)
      description: Add screenshots to help explain your changes
      
  - type: textarea
    id: related-issues
    attributes:
      label: Related Issues
      description: Link to related issues (e.g., "Fixes #123" or "Related to #456")
