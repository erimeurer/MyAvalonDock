/************************************************************************
   AvalonDock

   Copyright (C) 2007-2013 Xceed Software Inc.

   This program is provided to you under the terms of the Microsoft Public
   License (Ms-PL) as published at https://opensource.org/licenses/MS-PL
 ************************************************************************/

using System;

namespace AvalonDock.Themes
{
	/// <summary>
	/// Implements a modern futuristic dark theme with gradients and neon accents
	/// </summary>
	public class FuturisticDarkTheme : Theme
	{
		/// <inheritdoc/>
		public override Uri GetResourceUri()
		{
			return new Uri(
				"/AvalonDock.Themes.FuturisticDark;component/FuturisticDarkTheme.xaml",
				UriKind.Relative);
		}
	}
}
